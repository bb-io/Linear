using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class ConnectionDto<T>
{
    [JsonProperty("nodes")]
    public List<T> Nodes { get; set; } = [];

    [JsonProperty("pageInfo")]
    public PageInfoDto PageInfo { get; set; } = new();
}
