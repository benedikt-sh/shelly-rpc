using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Webhook;

/// <summary>
///		Events of all component types that can trigger a webhook, as returned by Webhook.ListAllSupported.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Webhook#webhooklistallsupported
/// </summary>
public class WebhookAllSupportedEvents
{
	/// <summary>
	///		Supported events. Each entry contains one event by its name.
	/// </summary>
	[JsonPropertyName("types")]
	public Dictionary<string, WebhookEvent>[] Types { get; set; } = [];

	/// <summary>
	///		Index of the first event in the response.
	/// </summary>
	[JsonPropertyName("offset")]
	public int Offset { get; set; }

	/// <summary>
	///		Total number of supported events.
	/// </summary>
	[JsonPropertyName("total")]
	public int Total { get; set; }
}
