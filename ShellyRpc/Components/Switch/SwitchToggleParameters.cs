using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Switch;

internal sealed class SwitchToggleParameters
{
	[JsonPropertyName("tag")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Tag { get; set; }

	[JsonPropertyName("id")]
	public int Id { get; set; }
}
