using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Shelly;

internal sealed class ShellyUpdateParameters
{
	[JsonPropertyName("stage")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public FirmwareStage? Stage { get; set; }

	[JsonPropertyName("url")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Url { get; set; }
}
