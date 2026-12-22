using System.Text.Json.Serialization;

namespace ShellyRpc.Components.PlugsUi;

/// <summary>
///		Colors of the LEDs of the plug by the state of the output.
/// </summary>
public class PlugsUiConfigSwitchColors
{
	/// <summary>
	///		Color while the output is on.
	/// </summary>
	[JsonPropertyName("on")]
	public PlugsUiConfigColor On { get; set; } = new PlugsUiConfigColor();

	/// <summary>
	///		Color while the output is off.
	/// </summary>
	[JsonPropertyName("off")]
	public PlugsUiConfigColor Off { get; set; } = new PlugsUiConfigColor();
}
