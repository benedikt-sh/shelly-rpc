using System.Text.Json.Serialization;

namespace ShellyRpc.Components.PlugsUi;

/// <summary>
///		Changes to the colors of the LEDs of the plug by the state of the output.
/// </summary>
public class PlugsUiConfigSwitchColorsUpdate
{
	/// <summary>
	///		Changes to the color while the output is on.
	/// </summary>
	[JsonPropertyName("on")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public PlugsUiConfigColorUpdate? On { get; set; }

	/// <summary>
	///		Changes to the color while the output is off.
	/// </summary>
	[JsonPropertyName("off")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public PlugsUiConfigColorUpdate? Off { get; set; }
}
