using System.Text.Json.Serialization;

namespace ShellyRpc.Components.PlugsUi;

/// <summary>
///		Changes to the colors of the LEDs of the plug.
/// </summary>
public class PlugsUiConfigColorsUpdate
{
	/// <summary>
	///		Changes to the colors used in the mode <c>switch</c>.
	/// </summary>
	[JsonPropertyName("switch:0")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public PlugsUiConfigSwitchColorsUpdate? Switch0 { get; set; }

	/// <summary>
	///		Changes to the brightness used in the mode <c>power</c>.
	/// </summary>
	[JsonPropertyName("power")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public PlugsUiConfigPowerColorUpdate? Power { get; set; }
}
