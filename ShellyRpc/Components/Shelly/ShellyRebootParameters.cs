using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Shelly;

internal sealed class ShellyRebootParameters
{
	[JsonPropertyName("delay_ms")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public int? Delay { get; set; }
}
