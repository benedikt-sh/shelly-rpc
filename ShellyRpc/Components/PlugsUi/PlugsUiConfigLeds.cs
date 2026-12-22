using System.Text.Json.Serialization;

namespace ShellyRpc.Components.PlugsUi;

/// <summary>
///		Configuration of the LEDs of the plug.
/// </summary>
public class PlugsUiConfigLeds
{
	/// <summary>
	///		Mode of the LEDs: <c>power</c> shows the power consumption, <c>switch</c> shows the state of the output,
	///		<c>off</c> disables the LEDs.
	/// </summary>
	[JsonPropertyName("mode")]
	public string Mode { get; set; } = string.Empty;

	/// <summary>
	///		Colors of the LEDs.
	/// </summary>
	[JsonPropertyName("colors")]
	public PlugsUiConfigColors Colors { get; set; } = new PlugsUiConfigColors();

	/// <summary>
	///		Configuration of the night mode.
	/// </summary>
	[JsonPropertyName("night_mode")]
	public PlugsUiConfigNightMode NightMode { get; set; } = new PlugsUiConfigNightMode();
}
