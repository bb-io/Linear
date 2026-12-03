using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class UploadedFileResponse
{
    [Display("Attachment ID")]
    public string AttachmentId { get; set; } = string.Empty;

    [Display("File name")]
    public string FileName { get; set; } = string.Empty;

    [Display("Content type")]
    public string ContentType { get; set; } = string.Empty;

    [Display("Size in bytes")]
    public long Size { get; set; }

    [Display("URL", Description = "The Linear file URL. Opening it requires access to the Linear workspace.")]
    public string Url { get; set; } = string.Empty;
}
