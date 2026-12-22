using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Webhook;

internal sealed class WebhookDeleteParameters
{
	[JsonPropertyName("id")]
	public int Id { get; set; }
}
