using Apps.Linear.Api;
using Apps.Linear.Constants;
using Apps.Linear.Extensions;
using Apps.Linear.Models.Dtos;
using Apps.Linear.Models.Identifiers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Linear.Handlers;

public class CommentDataHandler(InvocationContext invocationContext, [ActionParameter] CommentIdentifier identifier)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    private const int MaxDisplayLength = 60;

    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context,
        CancellationToken cancellationToken)
    {
        var filter = new Dictionary<string, object?>().AddIssueCommentsFilter(identifier.IssueId);

        if (!string.IsNullOrWhiteSpace(context.SearchString))
            filter["body"] = new { containsIgnoreCase = context.SearchString };

        var comments = await Client.Paginate<CommentDto>(GraphQlOperations.SearchComments,
            new Dictionary<string, object?> { ["filter"] = filter }, LinearClient.MaxPageSize);

        return comments.Select(x => new DataSourceItem(x.Id, CreateDisplayName(x)));
    }

    private static string CreateDisplayName(CommentDto comment)
    {
        var body = comment.Body.ReplaceLineEndings(" ").Trim();
        var shortBody = body.Length > MaxDisplayLength ? body[..MaxDisplayLength] + "..." : body;
        var issue = comment.Issue ?? comment.DocumentContent?.Issue;
        var issuePrefix = issue is null ? string.Empty : $"{issue.Identifier}: ";

        return $"{issuePrefix}{shortBody}";
    }
}
