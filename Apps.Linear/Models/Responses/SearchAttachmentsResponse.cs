using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class SearchAttachmentsResponse
{
    [Display("Attachments")]
    public List<AttachmentResponse> Attachments { get; set; } = [];
}
