using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Webhook;

/// <summary>
///		Result of the creation of a webhook, as returned by Webhook.Create.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Webhook#webhookcreate
/// </summary>
public class WebhookCreateResult
{
	/// <summary>
	///		Id of the created webhook.
	/// </summary>
	[JsonPropertyName("id")]
	public int Id { get; set; }

	/// <summary>
	///		Revision number of the webhooks after the change.
	/// </summary>
	[JsonPropertyName("rev")]
	public int Revision { get; set; }
}
