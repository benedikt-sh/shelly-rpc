using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Switch;

internal sealed class SwitchSetParameters
{
	[JsonPropertyName("on")]
	public bool On { get; set; }

	[JsonPropertyName("toggle_after")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public double? ToggleAfter { get; set; }

	[JsonPropertyName("tag")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Tag { get; set; }

	[JsonPropertyName("id")]
	public int Id { get; set; }
}
