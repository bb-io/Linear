using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class ProjectDetailsDto
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("health")]
    public string? Health { get; set; }

    [JsonProperty("url")]
    public string Url { get; set; } = string.Empty;

    [JsonProperty("status")]
    public ProjectStatusDto? Status { get; set; }

    [JsonProperty("labels")]
    public ConnectionDto<ProjectLabelDto>? Labels { get; set; }

    [JsonProperty("teams")]
    public ConnectionDto<TeamDto>? Teams { get; set; }

    [JsonProperty("lead")]
    public UserDto? Lead { get; set; }

    [JsonProperty("members")]
    public ConnectionDto<UserDto>? Members { get; set; }

    [JsonProperty("startDate")]
    public DateTime? StartDate { get; set; }

    [JsonProperty("targetDate")]
    public DateTime? TargetDate { get; set; }

    [JsonProperty("createdAt")]
    public DateTime CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public DateTime UpdatedAt { get; set; }
}
