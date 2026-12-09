using Blackbird.Applications.Sdk.Common.Exceptions;

namespace Apps.Linear.Models.Dtos;

public class ProjectIssueStatusCheckDto
{
    public IssueExistenceConnectionDto? ExistingIssues { get; set; }
    public IssueExistenceConnectionDto? BlockingIssues { get; set; }

    public bool IsComplete()
    {
        if (ExistingIssues?.Nodes is null || BlockingIssues?.Nodes is null)
            throw new PluginApplicationException("Linear returned an incomplete project issue status response.");

        return ExistingIssues.Nodes.Count > 0 && BlockingIssues.Nodes.Count == 0;
    }
}

public class IssueExistenceConnectionDto
{
    public List<IssueReferenceDto>? Nodes { get; set; }
}
