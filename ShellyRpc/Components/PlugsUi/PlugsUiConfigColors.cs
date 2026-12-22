using System.Text.Json.Serialization;

namespace ShellyRpc.Components.PlugsUi;

/// <summary>
///		Colors of the LEDs of the plug.
/// </summary>
public class PlugsUiConfigColors
{
	/// <summary>
	///		Colors used in the mode <c>switch</c>.
	/// </summary>
	[JsonPropertyName("switch:0")]
	public PlugsUiConfigSwitchColors Switch0 { get; set; } = new PlugsUiConfigSwitchColors();

	/// <summary>
	///		Brightness used in the mode <c>power</c>.
	/// </summary>
	[JsonPropertyName("power")]
	public PlugsUiConfigPowerColor Power { get; set; } = new PlugsUiConfigPowerColor();
}
