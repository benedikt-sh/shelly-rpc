using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Matter;

internal sealed class MatterSetConfigParameters
{
	[JsonPropertyName("config")]
	public MatterConfigUpdate Config { get; set; } = new MatterConfigUpdate();
}
