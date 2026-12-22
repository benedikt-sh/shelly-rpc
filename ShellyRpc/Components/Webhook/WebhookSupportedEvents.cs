using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Webhook;

/// <summary>
///		Events that can trigger a webhook on the device, as returned by Webhook.ListSupported.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Webhook#webhooklistsupported
/// </summary>
public class WebhookSupportedEvents
{
	/// <summary>
	///		Supported events by their name, for example <c>switch.on</c>.
	/// </summary>
	[JsonPropertyName("types")]
	public Dictionary<string, WebhookEvent> Types { get; set; } = new Dictionary<string, WebhookEvent>();
}
