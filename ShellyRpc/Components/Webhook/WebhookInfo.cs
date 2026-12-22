using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Webhook;

/// <summary>
///		Webhook of the device.
/// </summary>
public class WebhookInfo
{
	/// <summary>
	///		Id of the webhook.
	/// </summary>
	[JsonPropertyName("id")]
	public int Id { get; set; }

	/// <summary>
	///		Id of the component instance that triggers the event.
	/// </summary>
	[JsonPropertyName("cid")]
	public int ComponentInstanceId { get; set; }

	/// <summary>
	///		<c>true</c> if the webhook is enabled, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	public bool Enabled { get; set; }

	/// <summary>
	///		Event that triggers the webhook, for example <c>switch.on</c>.
	/// </summary>
	[JsonPropertyName("event")]
	public string EventType { get; set; } = string.Empty;

	/// <summary>
	///		Name of the webhook, <c>null</c> if no name is set.
	/// </summary>
	[JsonPropertyName("name")]
	public string? Name { get; set; }

	/// <summary>
	///		Validation of certificates: <c>null</c> verifies them with the built-in CA bundle, <c>user_ca.pem</c> with
	///		the CA uploaded by the user, <c>*</c> disables the validation.
	/// </summary>
	[JsonPropertyName("ssl_ca")]
	public string? SslCa { get; set; }

	/// <summary>
	///		Urls called by the webhook.
	/// </summary>
	[JsonPropertyName("urls")]
	public string[] Urls { get; set; } = [];

	/// <summary>
	///		Start and end of the period in which the webhook is active, in the format <c>HH:MM</c>. <c>null</c> if it is
	///		always active.
	/// </summary>
	[JsonPropertyName("active_between")]
	public string[]? ActiveBetween { get; set; }

	/// <summary>
	///		Expression that has to be true for the webhook to be called, <c>null</c> if there is none.
	/// </summary>
	[JsonPropertyName("condition")]
	public string? Condition { get; set; }

	/// <summary>
	///		Minimum seconds between two calls. <c>0</c> if the webhook is called for every event, negative if only when
	///		the condition becomes true.
	/// </summary>
	[JsonPropertyName("repeat_period")]
	public int RepeatPeriod { get; set; }
}
