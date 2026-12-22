using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Webhook;

/// <summary>
///		Webhooks of the device, as returned by Webhook.List.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Webhook#webhooklist
/// </summary>
public class WebhookList
{
	/// <summary>
	///		Webhooks of the device.
	/// </summary>
	[JsonPropertyName("hooks")]
	public WebhookInfo[] Webhooks { get; set; } = [];

	/// <summary>
	///		Revision number of the webhooks.
	/// </summary>
	[JsonPropertyName("rev")]
	public int Revision { get; set; }
}
