using Apps.Linear.Constants;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Handlers.Static;

public class ClearableIssueFieldDataHandler : IStaticDataSourceItemHandler
{
    public IEnumerable<DataSourceItem> GetData() =>
    [
        new(ClearableIssueFields.Assignee, "Assignee"),
        new(ClearableIssueFields.DueDate, "Due date"),
        new(ClearableIssueFields.Description, "Description"),
        new(ClearableIssueFields.Priority, "Priority"),
        new(ClearableIssueFields.Parent, "Parent issue"),
        new(ClearableIssueFields.Project, "Project"),
        new(ClearableIssueFields.Cycle, "Cycle")
    ];
}
