using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Switch;

internal sealed class SwitchResetCountersParameters
{
	[JsonPropertyName("type")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public SwitchCounterType[]? Types { get; set; }

	[JsonPropertyName("id")]
	public int Id { get; set; }
}
