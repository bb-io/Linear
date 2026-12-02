using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Metadata;

namespace Apps.Linear;

public class Application : IApplication, ICategoryProvider
{
    public string Name => "Linear";

    public IEnumerable<ApplicationCategory> Categories
    {
        get => [ApplicationCategory.ProjectManagementAndProductivity, ApplicationCategory.TaskManagement];
        set { }
    }

    public T GetInstance<T>()
    {
        throw new NotImplementedException();
    }
}
