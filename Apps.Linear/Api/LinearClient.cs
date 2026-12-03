using System.Net;
using System.Net.Http.Headers;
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
    public const int DefaultPageSize = 50;
    public const int MaxPageSize = 250;

    private const string GraphQlEndpoint = "graphql";
    private const int MaxErrorMessageLength = 300;

    private static readonly HttpClient FileUploadClient = new() { Timeout = TimeSpan.FromMinutes(10) };

    public LinearClient(IEnumerable<AuthenticationCredentialsProvider> creds) : base(new RestClientOptions
    {
        BaseUrl = new Uri("https://api.linear.app"),
        Timeout = TimeSpan.FromMinutes(10)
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

    public Task<List<T>> Paginate<T>(string query, Dictionary<string, object?> variables,
        int pageSize = DefaultPageSize)
    {
        return Paginate<ConnectionDto<T>, T>(query, variables, x => x, pageSize);
    }

    public async Task<List<T>> Paginate<TResult, T>(string query, Dictionary<string, object?> variables,
        Func<TResult, ConnectionDto<T>> selectConnection, int pageSize = DefaultPageSize)
    {
        var items = new List<T>();
        string? cursor = null;

        do
        {
            var pageVariables = new Dictionary<string, object?>(variables)
            {
                ["first"] = pageSize,
                ["after"] = cursor
            };

            var result = await ExecuteGraphQl<TResult>(query, pageVariables);
            var page = selectConnection(result);
            items.AddRange(page.Nodes);

            var nextCursor = page.PageInfo.HasNextPage ? page.PageInfo.EndCursor : null;
            if (nextCursor is not null && nextCursor == cursor)
                throw new PluginApplicationException("Linear returned the same page twice. Please try again later.");

            cursor = nextCursor;
        }
        while (cursor is not null);

        return items;
    }

    public async Task<T> ExecuteMutation<T>(string mutation, object variables, string operation)
        where T : MutationPayloadDto
    {
        var payload = await ExecuteGraphQl<T>(mutation, variables);

        if (!payload.Success)
            throw new PluginApplicationException($"Linear could not {operation}. Please try again later.");

        return payload;
    }

    public static async Task UploadFileContent(UploadFileDto uploadFile, byte[] content, string contentType)
    {
        using var request = new HttpRequestMessage(HttpMethod.Put, uploadFile.UploadUrl);
        request.Content = new ByteArrayContent(content);
        request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
        request.Headers.CacheControl = CacheControlHeaderValue.Parse("public, max-age=31536000");

        foreach (var header in uploadFile.Headers)
        {
            if (!request.Headers.TryAddWithoutValidation(header.Key, header.Value))
                request.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        using var response = await FileUploadClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
            throw new PluginApplicationException(
                $"Linear could not store the file (status code {(int)response.StatusCode}). Please try again later.");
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
