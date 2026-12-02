using Apps.Linear.Constants;
using Apps.Linear.Extensions;
using Apps.Linear.Models.Dtos;
using Apps.Linear.Models.Identifiers;
using Apps.Linear.Models.Requests;
using Apps.Linear.Models.Responses;
using Apps.Linear.Utils;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Linear.Actions;

[ActionList("Comments")]
public class CommentActions(InvocationContext invocationContext) : Invocable(invocationContext)
{
    private const string GetCommentQuery = $$"""
        query($id: String!) {
            result: comment(id: $id) { {{GraphQlFields.Comment}} }
        }
        """;

    private const string SearchCommentsQuery = $$"""
        query($filter: CommentFilter, $first: Int, $after: String) {
            result: comments(filter: $filter, first: $first, after: $after) {
                nodes { {{GraphQlFields.Comment}} }
                pageInfo { hasNextPage endCursor }
            }
        }
        """;

    private const string CreateCommentMutation = $$"""
        mutation($input: CommentCreateInput!) {
            result: commentCreate(input: $input) { success comment { {{GraphQlFields.Comment}} } }
        }
        """;

    private const string UpdateCommentMutation = $$"""
        mutation($id: String!, $input: CommentUpdateInput!) {
            result: commentUpdate(id: $id, input: $input) { success comment { {{GraphQlFields.Comment}} } }
        }
        """;

    private const string DeleteCommentMutation = """
        mutation($id: String!) {
            result: commentDelete(id: $id) { success }
        }
        """;

    [Action("Get comment",Description = "Get a comment with its Markdown body, issue, author and creation and update dates.")]
    public async Task<CommentResponse> GetComment([ActionParameter] CommentIdentifier input)
    {
        InputValidator.ValidateRequired(input.CommentId, "Comment ID");

        var comment = await Client.ExecuteGraphQl<CommentDto>(GetCommentQuery, new { id = input.CommentId.Trim() });

        return new CommentResponse(comment);
    }

    [Action("Search comments", Description = "Search comments on an issue by text, author and creation date, sorted by creation date and optionally limited, for example to get the latest matching comment.")]
    public async Task<SearchCommentsResponse> SearchComments([ActionParameter] IssueIdentifier issue,
        [ActionParameter] SearchCommentsRequest input)
    {
        InputValidator.ValidateRequired(issue.IssueId, "Issue ID");
        InputValidator.ValidateDateRange(input.CreatedAfter, input.CreatedBefore, "Created after", "Created before");
        InputValidator.ValidatePositive(input.Limit, "Limit");

        var variables = new Dictionary<string, object?> { ["filter"] = CreateSearchCommentsFilter(issue, input) };
        var comments = await Client.Paginate<CommentDto>(SearchCommentsQuery, variables);

        var sortedComments = input.SortOrder == SortOrders.OldestFirst
            ? comments.OrderBy(x => x.CreatedAt)
            : comments.OrderByDescending(x => x.CreatedAt);

        var result = sortedComments
            .Take(input.Limit ?? int.MaxValue)
            .Select(x => new CommentResponse(x))
            .ToList();

        return new()
        {
            Comments = result,
            TotalCount = result.Count
        };
    }

    [Action("Create comment", Description = "Add a Markdown comment to an issue and return the created comment.")]
    public async Task<CommentResponse> CreateComment([ActionParameter] IssueIdentifier issue,
        [ActionParameter] CommentBodyRequest input)
    {
        InputValidator.ValidateRequired(issue.IssueId, "Issue ID");
        InputValidator.ValidateRequired(input.Body, "Body");

        var variables = new
        {
            input = new { issueId = issue.IssueId.Trim(), body = input.Body }
        };

        var payload = await Client.ExecuteMutation<CommentPayloadDto>(CreateCommentMutation, variables,
            "create the comment");

        return new CommentResponse(payload.Comment);
    }

    [Action("Update comment", Description = "Replace the Markdown body of a comment.")]
    public async Task<CommentResponse> UpdateComment([ActionParameter] CommentIdentifier comment,
        [ActionParameter] CommentBodyRequest input)
    {
        InputValidator.ValidateRequired(comment.CommentId, "Comment ID");
        InputValidator.ValidateRequired(input.Body, "Body");

        var variables = new
        {
            id = comment.CommentId.Trim(),
            input = new { body = input.Body }
        };

        var payload = await Client.ExecuteMutation<CommentPayloadDto>(UpdateCommentMutation, variables,
            "update the comment");

        return new CommentResponse(payload.Comment);
    }

    [Action("Delete comment", Description = "Delete a comment.")]
    public async Task DeleteComment([ActionParameter] CommentIdentifier comment)
    {
        InputValidator.ValidateRequired(comment.CommentId, "Comment ID");

        await Client.ExecuteMutation<MutationPayloadDto>(DeleteCommentMutation, new { id = comment.CommentId.Trim() },
            "delete the comment");
    }

    private static Dictionary<string, object?> CreateSearchCommentsFilter(IssueIdentifier issue,
        SearchCommentsRequest input)
    {
        var filter = new Dictionary<string, object?>()
            .AddIdFilter("issue", issue.IssueId)
            .AddIdFilter("user", input.AuthorId)
            .AddDateRangeFilter("createdAt", input.CreatedAfter, input.CreatedBefore);

        if (!string.IsNullOrWhiteSpace(input.TextContains))
            filter["body"] = new { containsIgnoreCase = input.TextContains.Trim() };

        return filter;
    }
}
