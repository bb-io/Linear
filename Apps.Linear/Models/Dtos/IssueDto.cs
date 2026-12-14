using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class IssueDto
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("identifier")]
    public string Identifier { get; set; } = string.Empty;

    [JsonProperty("url")]
    public string Url { get; set; } = string.Empty;

    [JsonProperty("title")]
    public string Title { get; set; } = string.Empty;

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("priority")]
    public int Priority { get; set; }

    [JsonProperty("priorityLabel")]
    public string PriorityLabel { get; set; } = string.Empty;

    [JsonProperty("dueDate")]
    public DateTime? DueDate { get; set; }

    [JsonProperty("createdAt")]
    public DateTime CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public DateTime UpdatedAt { get; set; }

    [JsonProperty("team")]
    public TeamDto? Team { get; set; }
    
    [JsonProperty("estimate")]
    public double? Estimate { get; set; }

    [JsonProperty("state")]
    public WorkflowStateDto? State { get; set; }

    [JsonProperty("labels")]
    public ConnectionDto<LabelDto>? Labels { get; set; }

    [JsonProperty("parent")]
    public IssueReferenceDto? Parent { get; set; }

    [JsonProperty("project")]
    public ProjectDto? Project { get; set; }

    [JsonProperty("cycle")]
    public CycleDto? Cycle { get; set; }

    [JsonProperty("assignee")]
    public UserDto? Assignee { get; set; }

    [JsonProperty("creator")]
    public UserDto? Creator { get; set; }
}
