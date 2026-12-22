using System.Text.Json.Serialization;

namespace ShellyRpc.Components.PlugsUi;

/// <summary>
///		Configuration of the button of the plug.
/// </summary>
public class PlugsUiConfigControls
{
	/// <summary>
	///		Effect of the button on the output.
	/// </summary>
	[JsonPropertyName("switch:0")]
	public PlugsUiConfigSwitchControl Switch0 { get; set; } = new PlugsUiConfigSwitchControl();
}
