using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class ResultDataDto<T>
{
    [JsonProperty("result")]
    public T Result { get; set; } = default!;
}
