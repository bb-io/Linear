using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class UploadFilesResponse
{
    [Display("Files")]
    public List<UploadedFileResponse> Files { get; set; } = [];

    [Display("File URLs")]
    public List<string> FileUrls { get; set; } = [];
}
