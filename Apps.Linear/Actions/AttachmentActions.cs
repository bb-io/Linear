using Apps.Linear.Api;
using Apps.Linear.Constants;
using Apps.Linear.Models.Dtos;
using Apps.Linear.Models.Identifiers;
using Apps.Linear.Models.Requests;
using Apps.Linear.Models.Responses;
using Apps.Linear.Utils;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Files;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Utils.Extensions.Files;
using Blackbird.Applications.SDK.Extensions.FileManagement.Interfaces;

namespace Apps.Linear.Actions;

[ActionList("Links and files")]
public class AttachmentActions(InvocationContext invocationContext, IFileManagementClient fileManagementClient)
    : Invocable(invocationContext)
{
    private const string DefaultContentType = "application/octet-stream";

    private const string CreateAttachmentMutation = $$"""
        mutation($input: AttachmentCreateInput!) {
            result: attachmentCreate(input: $input) { success attachment { {{GraphQlFields.Attachment}} } }
        }
        """;

    private const string SearchAttachmentsQuery = $$"""
        query($id: String!, $filter: AttachmentFilter, $first: Int, $after: String) {
            result: issue(id: $id) {
                connection: attachments(filter: $filter, first: $first, after: $after) {
                    nodes { {{GraphQlFields.Attachment}} }
                    pageInfo { hasNextPage endCursor }
                }
            }
        }
        """;

    private const string FileUploadMutation = """
        mutation($contentType: String!, $filename: String!, $size: Int!) {
            result: fileUpload(contentType: $contentType, filename: $filename, size: $size) {
                success
                uploadFile { uploadUrl assetUrl headers { key value } }
            }
        }
        """;

    [Action("Add link to issue", Description = "Attach an external link with a title and optional description to an issue.")]
    public async Task<AttachmentResponse> AddLinkToIssue([ActionParameter] IssueIdentifier issue,
        [ActionParameter] AddLinkRequest input)
    {
        InputValidator.ValidateRequired(issue.IssueId, "Issue ID");
        InputValidator.ValidateRequired(input.Url, "URL");
        InputValidator.ValidateRequired(input.Title, "Title");

        if (!Uri.TryCreate(input.Url.Trim(), UriKind.Absolute, out _))
            throw new PluginMisconfigurationException("'URL' must be an absolute URL, for example https://example.com.");

        var attachment = await CreateAttachment(issue.IssueId, input.Title, input.Url, input.Description);

        return new AttachmentResponse(attachment);
    }

    [Action("Search issue attachments", Description = "List the links and files attached to an issue, optionally filtered by title or URL.")]
    public async Task<SearchAttachmentsResponse> SearchIssueAttachments([ActionParameter] IssueIdentifier issue,
        [ActionParameter] SearchAttachmentsRequest input)
    {
        InputValidator.ValidateRequired(issue.IssueId, "Issue ID");

        var filter = new Dictionary<string, object?>();

        if (!string.IsNullOrWhiteSpace(input.TitleContains))
            filter["title"] = new { containsIgnoreCase = input.TitleContains.Trim() };

        if (!string.IsNullOrWhiteSpace(input.UrlContains))
            filter["url"] = new { containsIgnoreCase = input.UrlContains.Trim() };

        var variables = new Dictionary<string, object?>
        {
            ["id"] = issue.IssueId.Trim(),
            ["filter"] = filter
        };

        var attachments = await Client.Paginate<NestedConnectionDto<AttachmentDto>, AttachmentDto>(
            SearchAttachmentsQuery, variables, x => x.Connection);

        return new()
        {
            Attachments = attachments.Select(x => new AttachmentResponse(x)).ToList(),
            TotalCount = attachments.Count
        };
    }

    [Action("Upload files to issue", Description = "Upload one or more files to Linear and attach them to an issue. Returns the attached files with their Linear URLs.")]
    public async Task<UploadFilesResponse> UploadFilesToIssue([ActionParameter] IssueIdentifier issue,
        [ActionParameter] UploadFilesRequest input)
    {
        InputValidator.ValidateRequired(issue.IssueId, "Issue ID");

        var files = input.Files?.ToList() ?? [];
        if (files.Count == 0)
            throw new PluginMisconfigurationException("Please add at least one file to 'Files'.");

        var uploadedFiles = new List<UploadedFileResponse>();

        foreach (var file in files)
            uploadedFiles.Add(await UploadFile(issue.IssueId, file));

        return new()
        {
            Files = uploadedFiles,
            FileUrls = uploadedFiles.Select(x => x.Url).ToList()
        };
    }

    private async Task<UploadedFileResponse> UploadFile(string issueId, FileReference file)
    {
        var fileName = string.IsNullOrWhiteSpace(file.Name) ? "file" : file.Name;
        var contentType = string.IsNullOrWhiteSpace(file.ContentType) ? DefaultContentType : file.ContentType;

        await using var stream = await fileManagementClient.DownloadAsync(file);
        var content = await stream.GetByteData();

        var uploadVariables = new { contentType, filename = fileName, size = content.Length };
        var uploadPayload = await Client.ExecuteMutation<UploadPayloadDto>(FileUploadMutation, uploadVariables,
            $"prepare the upload of '{fileName}'");

        var uploadFile = uploadPayload.UploadFile
            ?? throw new PluginApplicationException($"Linear did not return an upload URL for '{fileName}'. Please try again later.");

        await LinearClient.UploadFileContent(uploadFile, content, contentType);

        var attachment = await CreateAttachment(issueId, fileName, uploadFile.AssetUrl, null);

        return new()
        {
            AttachmentId = attachment.Id,
            FileName = fileName,
            ContentType = contentType,
            Size = content.Length,
            Url = uploadFile.AssetUrl
        };
    }

    private async Task<AttachmentDto> CreateAttachment(string issueId, string title, string url, string? description)
    {
        var attachmentInput = new Dictionary<string, object?>
        {
            ["issueId"] = issueId.Trim(),
            ["title"] = title.Trim(),
            ["url"] = url.Trim()
        };

        if (!string.IsNullOrWhiteSpace(description))
            attachmentInput["subtitle"] = description.Trim();

        var payload = await Client.ExecuteMutation<AttachmentPayloadDto>(CreateAttachmentMutation,
            new { input = attachmentInput }, $"attach '{title}' to the issue");

        return payload.Attachment;
    }
}
