using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Webhook;

internal sealed class WebhookCreateParameters
{
	[JsonPropertyName("event")]
	public string EventType { get; set; } = string.Empty;

	[JsonPropertyName("cid")]
	public int ComponentInstanceId { get; set; }

	[JsonPropertyName("urls")]
	public string[] Urls { get; set; } = [];

	[JsonPropertyName("enable")]
	public bool Enabled { get; set; }

	[JsonPropertyName("name")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Name { get; set; }

	[JsonPropertyName("ssl_ca")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? SslCa { get; set; }

	[JsonPropertyName("active_between")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string[]? ActiveBetween { get; set; }

	[JsonPropertyName("condition")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Condition { get; set; }

	[JsonPropertyName("repeat_period")]
	public int RepeatPeriod { get; set; }
}
