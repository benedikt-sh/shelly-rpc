using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Webhook;

internal sealed class WebhookUpdateParameters
{
	[JsonPropertyName("id")]
	public int Id { get; set; }

	[JsonPropertyName("event")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string> EventType { get; set; }

	[JsonPropertyName("cid")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<int> ComponentInstanceId { get; set; }

	[JsonPropertyName("urls")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string[]> Urls { get; set; }

	[JsonPropertyName("enable")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> Enabled { get; set; }

	[JsonPropertyName("name")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> Name { get; set; }

	[JsonPropertyName("ssl_ca")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> SslCa { get; set; }

	[JsonPropertyName("active_between")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string[]?> ActiveBetween { get; set; }

	[JsonPropertyName("condition")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> Condition { get; set; }

	[JsonPropertyName("repeat_period")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<int> RepeatPeriod { get; set; }
}
