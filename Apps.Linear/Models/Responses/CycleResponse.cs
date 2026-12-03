using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class CycleResponse
{
    public CycleResponse()
    {
    }

    public CycleResponse(CycleDto cycle)
    {
        CycleId = cycle.Id;
        Number = cycle.Number;
        Name = cycle.DisplayName;
        Description = cycle.Description;
        TeamId = cycle.Team?.Id;
        TeamName = cycle.Team?.Name;
        StartsAt = cycle.StartsAt;
        EndsAt = cycle.EndsAt;
        CompletedAt = cycle.CompletedAt;
        IsActive = cycle.IsActive;
        IsPast = cycle.IsPast;
        IsFuture = cycle.IsFuture;
        Progress = cycle.Progress;
    }

    [Display("Cycle ID")]
    public string CycleId { get; set; } = string.Empty;

    [Display("Number")]
    public int Number { get; set; }

    [Display("Name", Description = "The cycle name, or Cycle and its number when the cycle has no name.")]
    public string Name { get; set; } = string.Empty;

    [Display("Description")]
    public string? Description { get; set; }

    [Display("Team ID")]
    public string? TeamId { get; set; }

    [Display("Team name")]
    public string? TeamName { get; set; }

    [Display("Starts at")]
    public DateTime? StartsAt { get; set; }

    [Display("Ends at")]
    public DateTime? EndsAt { get; set; }

    [Display("Completed at")]
    public DateTime? CompletedAt { get; set; }

    [Display("Is current")]
    public bool IsActive { get; set; }

    [Display("Is past")]
    public bool IsPast { get; set; }

    [Display("Is upcoming")]
    public bool IsFuture { get; set; }

    [Display("Progress", Description = "The share of completed estimate points, from 0 to 1.")]
    public double Progress { get; set; }
}
