using Apps.Linear.Constants;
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

    private const string CommentsQuery = $$"""
        query($filter: CommentFilter) {
            result: comments(first: 50, filter: $filter, orderBy: createdAt) { nodes { {{GraphQlFields.Comment}} } }
        }
        """;

    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context,
        CancellationToken cancellationToken)
    {
        var filter = new Dictionary<string, object>();

        if (!string.IsNullOrWhiteSpace(identifier.IssueId))
            filter["issue"] = new { id = new { eq = identifier.IssueId } };

        if (!string.IsNullOrWhiteSpace(context.SearchString))
            filter["body"] = new { containsIgnoreCase = context.SearchString };

        var comments = await Client.ExecuteGraphQl<ConnectionDto<CommentDto>>(CommentsQuery, new { filter });

        return comments.Nodes.Select(x => new DataSourceItem(x.Id, CreateDisplayName(x)));
    }

    private static string CreateDisplayName(CommentDto comment)
    {
        var body = comment.Body.ReplaceLineEndings(" ").Trim();
        var shortBody = body.Length > MaxDisplayLength ? body[..MaxDisplayLength] + "..." : body;
        var issue = comment.Issue is null ? string.Empty : $"{comment.Issue.Identifier}: ";

        return $"{issue}{shortBody}";
    }
}
