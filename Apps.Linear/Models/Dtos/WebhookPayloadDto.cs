using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class WebhookPayloadDto : MutationPayloadDto
{
    [JsonProperty("webhook")]
    public WebhookDto Webhook { get; set; } = new();
}
