using Apps.Linear.Constants;
using Apps.Linear.Handlers.Static;
using Apps.Linear.Models.Dtos;
using Apps.Linear.Models.Identifiers;
using Apps.Linear.Models.Requests;
using Apps.Linear.Models.Responses;
using Apps.Linear.Utils;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Linear.Actions;

[ActionList("Relations")]
public class RelationActions(InvocationContext invocationContext) : Invocable(invocationContext)
{
    private static readonly Dictionary<string, string> IncomingRelationTypes = new()
    {
        [RelationTypes.Blocks] = RelationTypes.BlockedBy,
        [RelationTypes.Duplicate] = RelationTypes.DuplicatedBy
    };

    [Action("Create issue relation", Description = "Link two issues as related, blocking, blocked by or duplicate.")]
    public async Task<IssueRelationResponse> CreateIssueRelation([ActionParameter] IssueIdentifier issue,
        [ActionParameter] CreateIssueRelationRequest input)
    {
        InputValidator.ValidateRequired(issue.IssueId, "Issue ID");
        InputValidator.ValidateRequired(input.RelatedIssueId, "Related issue ID");
        InputValidator.ValidateRequired(input.RelationType, "Relation type");

        var relationType = input.RelationType.Trim();
        if (new CreateRelationTypeDataHandler().GetData().All(x => x.Value != relationType))
            throw new PluginMisconfigurationException(
                "'Relation type' must be one of: related, blocks, blocked_by or duplicate.");

        var issueId = issue.IssueId.Trim();
        var relatedIssueId = input.RelatedIssueId.Trim();
        var isBlockedBy = relationType == RelationTypes.BlockedBy;

        var relationInput = new
        {
            type = isBlockedBy ? RelationTypes.Blocks : relationType,
            issueId = isBlockedBy ? relatedIssueId : issueId,
            relatedIssueId = isBlockedBy ? issueId : relatedIssueId
        };

        var payload = await Client.ExecuteMutation<IssueRelationPayloadDto>(GraphQlOperations.CreateIssueRelation,
            new { input = relationInput }, "create the issue relation");

        var relation = payload.IssueRelation;
        var sourceIssue = isBlockedBy ? relation.RelatedIssue : relation.Issue;
        var targetIssue = isBlockedBy ? relation.Issue : relation.RelatedIssue;

        return new()
        {
            RelationId = relation.Id,
            RelationType = relationType,
            IssueId = sourceIssue.Id,
            IssueIdentifier = sourceIssue.Identifier,
            RelatedIssueId = targetIssue.Id,
            RelatedIssueIdentifier = targetIssue.Identifier
        };
    }

    [Action("Search related issues", Description = "List the issues related to an issue with the relation type and direction, optionally filtered by title and relation type.")]
    public async Task<SearchRelatedIssuesResponse> SearchRelatedIssues([ActionParameter] IssueIdentifier issue,
        [ActionParameter] SearchRelatedIssuesRequest input)
    {
        InputValidator.ValidateRequired(issue.IssueId, "Issue ID");

        var variables = new Dictionary<string, object?> { ["id"] = issue.IssueId.Trim() };

        var outgoingRelations = await Client.Paginate<NestedConnectionDto<IssueRelationDto>, IssueRelationDto>(
            GraphQlOperations.SearchOutgoingIssueRelations, variables, x => x.Connection);
        var incomingRelations = await Client.Paginate<NestedConnectionDto<IssueRelationDto>, IssueRelationDto>(
            GraphQlOperations.SearchIncomingIssueRelations, variables, x => x.Connection);

        var relatedIssues = outgoingRelations
            .Select(x => CreateRelatedIssue(x, x.RelatedIssue, x.Type, RelationDirections.Outgoing))
            .Concat(incomingRelations.Select(x =>
                CreateRelatedIssue(x, x.Issue, IncomingRelationTypes.GetValueOrDefault(x.Type, x.Type),
                    RelationDirections.Incoming)))
            .Where(x => MatchesFilters(x, input))
            .ToList();

        return new()
        {
            RelatedIssues = relatedIssues
        };
    }

    private static RelatedIssueResponse CreateRelatedIssue(IssueRelationDto relation, IssueReferenceDto issue,
        string relationType, string direction)
    {
        return new()
        {
            RelationId = relation.Id,
            RelationType = relationType,
            Direction = direction,
            IssueId = issue.Id,
            Identifier = issue.Identifier,
            Title = issue.Title,
            Url = issue.Url,
            StatusName = issue.State?.Name
        };
    }

    private static bool MatchesFilters(RelatedIssueResponse relatedIssue, SearchRelatedIssuesRequest input)
    {
        if (!string.IsNullOrWhiteSpace(input.TitleContains)
            && !relatedIssue.Title.Contains(input.TitleContains.Trim(), StringComparison.OrdinalIgnoreCase))
            return false;

        var relationTypes = input.RelationTypes?.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();

        return relationTypes is not { Count: > 0 } || relationTypes.Contains(relatedIssue.RelationType);
    }
}
