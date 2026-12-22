using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Webhook;

/// <summary>
///		Event that can trigger a webhook.
/// </summary>
public class WebhookEvent
{
	/// <summary>
	///		Attributes of the event that can be used in conditions and urls. Empty if there are none.
	/// </summary>
	[JsonPropertyName("attrs")]
	public WebhookEventAttribute[] Attributes { get; set; } = [];
}
