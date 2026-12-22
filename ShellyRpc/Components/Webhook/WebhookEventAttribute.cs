using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Webhook;

/// <summary>
///		Attribute of an event that can trigger a webhook.
/// </summary>
public class WebhookEventAttribute
{
	/// <summary>
	///		Name of the attribute.
	/// </summary>
	[JsonPropertyName("name")]
	public string Name { get; set; } = string.Empty;

	/// <summary>
	///		Type of the attribute: <c>boolean</c>, <c>number</c> or <c>string</c>.
	/// </summary>
	[JsonPropertyName("type")]
	public string Type { get; set; } = string.Empty;

	/// <summary>
	///		Description of the attribute.
	/// </summary>
	[JsonPropertyName("desc")]
	public string Description { get; set; } = string.Empty;
}
