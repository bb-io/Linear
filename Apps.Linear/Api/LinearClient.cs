using System.Net;
using Apps.Linear.Constants;
using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Utils.Extensions.Sdk;
using Blackbird.Applications.Sdk.Utils.RestSharp;
using Newtonsoft.Json;
using RestSharp;

namespace Apps.Linear.Api;

public class LinearClient : BlackBirdRestClient
{
    private const string GraphQlEndpoint = "graphql";
    private const int PageSize = 50;
    private const int MaxErrorMessageLength = 300;

    public LinearClient(IEnumerable<AuthenticationCredentialsProvider> creds) : base(new RestClientOptions
    {
        BaseUrl = new Uri("https://api.linear.app"),
        Timeout = TimeSpan.FromSeconds(180)
    })
    {
        this.AddDefaultHeader("Authorization", creds.Get(CredsNames.ApiKey).Value.Trim());
    }

    public async Task<T> ExecuteGraphQl<T>(string query, object? variables = null)
    {
        var body = JsonConvert.SerializeObject(new { query, variables });
        var request = new RestRequest(GraphQlEndpoint, Method.Post)
            .AddStringBody(body, DataFormat.Json);

        var response = await ExecuteWithErrorHandling<GraphQlResponseDto<T>>(request);

        if (response.Errors is { Count: > 0 })
            throw CreateGraphQlException(response.Errors, HttpStatusCode.OK);

        if (response.Data is null)
            throw new PluginApplicationException("Linear returned an empty response. Please try again later.");

        return response.Data.Result;
    }

    public async Task<List<T>> Paginate<T>(string query, Dictionary<string, object?> variables)
    {
        var items = new List<T>();
        string? cursor = null;

        do
        {
            var pageVariables = new Dictionary<string, object?>(variables)
            {
                ["first"] = PageSize,
                ["after"] = cursor
            };

            var page = await ExecuteGraphQl<ConnectionDto<T>>(query, pageVariables);
            items.AddRange(page.Nodes);
            cursor = page.PageInfo.HasNextPage ? page.PageInfo.EndCursor : null;
        }
        while (cursor is not null);

        return items;
    }

    protected override Exception ConfigureErrorException(RestResponse response)
    {
        if (response.StatusCode == 0)
            return new PluginApplicationException(
                $"Could not reach Linear: {response.ErrorMessage ?? response.ResponseStatus.ToString()}. Please try again later.");

        var errors = TryDeserializeErrors(response.Content);

        if (errors is { Count: > 0 })
            return CreateGraphQlException(errors, response.StatusCode);

        var message = string.IsNullOrWhiteSpace(response.Content)
            ? $"Linear request failed with status code {(int)response.StatusCode}."
            : Truncate(response.Content);

        return IsUserError(response.StatusCode)
            ? new PluginMisconfigurationException(message)
            : new PluginApplicationException(message);
    }

    private static Exception CreateGraphQlException(List<GraphQlErrorDto> errors, HttpStatusCode statusCode)
    {
        var error = errors.First();
        var code = error.Extensions?.Code;
        var message = Truncate(error.Extensions?.UserPresentableMessage ?? error.Message);

        if (code == "AUTHENTICATION_ERROR" || statusCode == HttpStatusCode.Unauthorized)
            return new PluginMisconfigurationException(
                $"{message} Please check the API key in your Linear connection.");

        if (code == "RATELIMITED" || statusCode == HttpStatusCode.TooManyRequests)
            return new PluginApplicationException(
                $"The Linear rate limit has been reached. Please try again later. {message}");

        if (error.Extensions?.UserError == true || IsUserError(statusCode))
            return new PluginMisconfigurationException(message);

        return new PluginApplicationException($"Linear returned an error: {message}");
    }

    private static List<GraphQlErrorDto>? TryDeserializeErrors(string? content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return null;

        try
        {
            return JsonConvert.DeserializeObject<GraphQlErrorsDto>(content)?.Errors;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static bool IsUserError(HttpStatusCode statusCode)
    {
        return statusCode is HttpStatusCode.BadRequest
            or HttpStatusCode.Unauthorized
            or HttpStatusCode.Forbidden
            or HttpStatusCode.NotFound;
    }

    private static string Truncate(string message)
    {
        return message.Length > MaxErrorMessageLength
            ? message[..MaxErrorMessageLength] + "..."
            : message;
    }
}
