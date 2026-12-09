using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class EntityExternalLinkPayloadDto : MutationPayloadDto
{
    [JsonProperty("entityExternalLink")]
    public EntityExternalLinkDto? EntityExternalLink { get; set; }
}

public class EntityExternalLinkDto
{
    public string Id { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}
