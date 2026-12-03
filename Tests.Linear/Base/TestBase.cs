using Apps.Linear.Actions;
using Apps.Linear.Api;
using Apps.Linear.Handlers;
using Apps.Linear.Models.Dtos;
using Apps.Linear.Models.Identifiers;
using Apps.Linear.Models.Requests;
using Apps.Linear.Models.Responses;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Tests.Linear.Base;

public class TestBase
{
    protected const string TestIssueTitle = "Blackbird test issue";

    private const string DeleteIssueMutation = """
        mutation($id: String!) {
            result: issueDelete(id: $id) { success }
        }
        """;

    private const string IssueDocumentContentQuery = """
        query($id: String!) {
            result: issue(id: $id) { documentContent { id } }
        }
        """;

    private const string CreateInlineCommentMutation = """
        mutation($input: CommentCreateInput!) {
            result: commentCreate(input: $input) { success comment { id } }
        }
        """;

    private readonly List<string> createdIssueIds = [];

    protected IEnumerable<AuthenticationCredentialsProvider> Creds { get; }

    protected InvocationContext InvocationContext { get; }

    protected FileManager FileManager { get; }

    protected TestBase()
    {
        var config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();

        Creds = config
            .GetSection("ConnectionDefinition")
            .GetChildren()
            .Select(x => new AuthenticationCredentialsProvider(x.Key, x.Value ?? string.Empty))
            .ToList();

        InvocationContext = new InvocationContext
        {
            AuthenticationCredentialsProviders = Creds
        };

        FileManager = new FileManager();
    }

    [TestCleanup]
    public async Task DeleteCreatedIssues()
    {
        var client = new LinearClient(Creds);

        foreach (var issueId in createdIssueIds)
            await client.ExecuteMutation<MutationPayloadDto>(DeleteIssueMutation, new { id = issueId }, "delete the test issue");

        createdIssueIds.Clear();
    }

    protected async Task<IssueResponse> CreateTestIssue(string? title = null)
    {
        var teams = await new TeamDataHandler(InvocationContext).GetDataAsync(new DataSourceContext(), CancellationToken.None);

        var issue = await new IssueActions(InvocationContext).CreateIssue(new CreateIssueRequest
        {
            TeamId = teams.First().Value,
            Title = title ?? TestIssueTitle
        });

        createdIssueIds.Add(issue.IssueId);

        return issue;
    }

    protected async Task<string> CreateInlineDescriptionComment(string issueId, string body)
    {
        const string quotedText = "inline comment target";
        var client = new LinearClient(Creds);

        await new IssueActions(InvocationContext).UpdateIssue(new IssueIdentifier { IssueId = issueId },
            new UpdateIssueRequest { Description = $"Description with an {quotedText}." });

        var issue = await client.ExecuteGraphQl<JObject>(IssueDocumentContentQuery, new { id = issueId });
        var documentContentId = issue["documentContent"]!["id"]!.ToString();

        var comment = await client.ExecuteGraphQl<JObject>(CreateInlineCommentMutation, new
        {
            input = new { documentContentId, body, quotedText }
        });

        return comment["comment"]!["id"]!.ToString();
    }

    protected void TrackCreatedIssue(string issueId)
    {
        createdIssueIds.Add(issueId);
    }

    protected static void PrintJsonResult(object? result)
    {
        Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
    }

    protected static void PrintDataHandlerResult(IEnumerable<DataSourceItem> items)
    {
        var itemList = items.ToList();
        Console.WriteLine($"Count: {itemList.Count}");

        foreach (var item in itemList)
            Console.WriteLine($"{item.Value} - {item.DisplayName}");
    }
}
