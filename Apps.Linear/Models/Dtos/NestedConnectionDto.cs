using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class NestedConnectionDto<T>
{
    [JsonProperty("connection")]
    public ConnectionDto<T> Connection { get; set; } = new();
}
