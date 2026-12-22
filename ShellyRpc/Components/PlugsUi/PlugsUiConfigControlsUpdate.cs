using System.Text.Json.Serialization;

namespace ShellyRpc.Components.PlugsUi;

/// <summary>
///		Changes to the configuration of the button of the plug.
/// </summary>
public class PlugsUiConfigControlsUpdate
{
	/// <summary>
	///		Changes to the effect of the button on the output.
	/// </summary>
	[JsonPropertyName("switch:0")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public PlugsUiConfigSwitchControlUpdate? Switch0 { get; set; }
}
