using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class ProjectUpdateResponse
{
    public ProjectUpdateResponse()
    {
    }

    public ProjectUpdateResponse(ProjectUpdateDto update)
    {
        ProjectUpdateId = update.Id;
        Body = update.Body;
        Url = update.Url;
        Health = update.Health;
        IsDiffHidden = update.IsDiffHidden;
        CreatedAt = update.CreatedAt;
        UpdatedAt = update.UpdatedAt;
        ProjectId = update.Project.Id;
        ProjectName = update.Project.Name;
        AuthorId = update.User?.Id;
        AuthorName = update.User?.Name;
    }

    [Display("Project update ID")]
    public string ProjectUpdateId { get; set; } = string.Empty;

    [Display("Body", Description = "The published project update in Markdown.")]
    public string Body { get; set; } = string.Empty;

    [Display("URL")]
    public string Url { get; set; } = string.Empty;

    [Display("Health", Description = "The preserved project health: onTrack, atRisk or offTrack.")]
    public string Health { get; set; } = string.Empty;

    [Display("Progress diff hidden")]
    public bool IsDiffHidden { get; set; }

    [Display("Created at")]
    public DateTime CreatedAt { get; set; }

    [Display("Updated at")]
    public DateTime UpdatedAt { get; set; }

    [Display("Project ID")]
    public string ProjectId { get; set; } = string.Empty;

    [Display("Project name")]
    public string? ProjectName { get; set; }

    [Display("Author ID")]
    public string? AuthorId { get; set; }

    [Display("Author name")]
    public string? AuthorName { get; set; }
}
