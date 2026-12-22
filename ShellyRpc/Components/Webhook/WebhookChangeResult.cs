using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Webhook;

/// <summary>
///		Result of a change of the webhooks, as returned by Webhook.Update, Webhook.Delete and Webhook.DeleteAll.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Webhook#webhookupdate
/// </summary>
public class WebhookChangeResult
{
	/// <summary>
	///		Revision number of the webhooks after the change.
	/// </summary>
	[JsonPropertyName("rev")]
	public int Revision { get; set; }
}
