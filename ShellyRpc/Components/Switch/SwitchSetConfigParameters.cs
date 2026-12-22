using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Switch;

internal sealed class SwitchSetConfigParameters
{
	[JsonPropertyName("config")]
	public SwitchConfigUpdate Config { get; set; } = new SwitchConfigUpdate();

	[JsonPropertyName("id")]
	public int Id { get; set; }
}
