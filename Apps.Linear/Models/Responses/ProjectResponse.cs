using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class ProjectResponse
{
    public ProjectResponse()
    {
    }

    public ProjectResponse(ProjectDetailsDto project)
    {
        ProjectId = project.Id;
        Name = project.Name;
        Description = project.Description;
        Url = project.Url;
        StatusId = project.Status?.Id;
        StatusName = project.Status?.Name;
        LabelIds = project.Labels?.Nodes.Select(x => x.Id).ToList() ?? [];
        LabelNames = project.Labels?.Nodes.Select(x => x.Name).ToList() ?? [];
        TeamIds = project.Teams?.Nodes.Select(x => x.Id).ToList() ?? [];
        TeamNames = project.Teams?.Nodes.Select(x => x.Name).ToList() ?? [];
        LeadId = project.Lead?.Id;
        LeadName = project.Lead?.Name;
        LeadEmail = project.Lead?.Email;
        MemberIds = project.Members?.Nodes.Select(x => x.Id).ToList() ?? [];
        MemberNames = project.Members?.Nodes.Select(x => x.Name).ToList() ?? [];
        StartDate = project.StartDate;
        TargetDate = project.TargetDate;
        CreatedAt = project.CreatedAt;
        UpdatedAt = project.UpdatedAt;
    }

    [Display("Project ID")]
    public string ProjectId { get; set; } = string.Empty;

    [Display("Name")]
    public string Name { get; set; } = string.Empty;

    [Display("Description", Description = "The short project summary.")]
    public string? Description { get; set; }

    [Display("URL")]
    public string Url { get; set; } = string.Empty;

    [Display("Status ID")]
    public string? StatusId { get; set; }

    [Display("Status name")]
    public string? StatusName { get; set; }

    [Display("Label IDs")]
    public List<string> LabelIds { get; set; } = [];

    [Display("Label names")]
    public List<string> LabelNames { get; set; } = [];

    [Display("Team IDs")]
    public List<string> TeamIds { get; set; } = [];

    [Display("Team names")]
    public List<string> TeamNames { get; set; } = [];

    [Display("Lead ID")]
    public string? LeadId { get; set; }

    [Display("Lead name")]
    public string? LeadName { get; set; }

    [Display("Lead email")]
    public string? LeadEmail { get; set; }

    [Display("Member IDs")]
    public List<string> MemberIds { get; set; } = [];

    [Display("Member names")]
    public List<string> MemberNames { get; set; } = [];

    [Display("Start date")]
    public DateTime? StartDate { get; set; }

    [Display("Target date")]
    public DateTime? TargetDate { get; set; }

    [Display("Created at")]
    public DateTime CreatedAt { get; set; }

    [Display("Updated at")]
    public DateTime UpdatedAt { get; set; }
}
