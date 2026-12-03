using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Files;

namespace Apps.Linear.Models.Requests;

public class UploadFilesRequest
{
    [Display("Files")]
    public IEnumerable<FileReference> Files { get; set; } = [];
}
