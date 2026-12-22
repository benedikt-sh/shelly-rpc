using System.Text.Json.Serialization;

namespace ShellyRpc.Components.PlugsUi;

/// <summary>
///		Changes to the configuration of the LEDs of the plug.
/// </summary>
public class PlugsUiConfigLedsUpdate
{
	/// <summary>
	///		Mode of the LEDs: <c>power</c> shows the power consumption, <c>switch</c> shows the state of the output,
	///		<c>off</c> disables the LEDs.
	/// </summary>
	[JsonPropertyName("mode")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string> Mode { get; set; }

	/// <summary>
	///		Changes to the colors of the LEDs.
	/// </summary>
	[JsonPropertyName("colors")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public PlugsUiConfigColorsUpdate? Colors { get; set; }

	/// <summary>
	///		Changes to the configuration of the night mode.
	/// </summary>
	[JsonPropertyName("night_mode")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public PlugsUiConfigNightModeUpdate? NightMode { get; set; }
}
