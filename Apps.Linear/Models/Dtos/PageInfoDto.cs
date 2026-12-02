using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class PageInfoDto
{
    [JsonProperty("hasNextPage")]
    public bool HasNextPage { get; set; }

    [JsonProperty("endCursor")]
    public string? EndCursor { get; set; }
}
