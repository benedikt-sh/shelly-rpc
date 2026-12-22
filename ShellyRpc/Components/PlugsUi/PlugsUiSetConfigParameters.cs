using System.Text.Json.Serialization;

namespace ShellyRpc.Components.PlugsUi;

internal sealed class PlugsUiSetConfigParameters
{
	[JsonPropertyName("config")]
	public PlugsUiConfigUpdate Config { get; set; } = new PlugsUiConfigUpdate();
}
