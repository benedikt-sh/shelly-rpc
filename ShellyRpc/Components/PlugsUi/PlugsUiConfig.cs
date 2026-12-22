using System.Text.Json.Serialization;

namespace ShellyRpc.Components.PlugsUi;

/// <summary>
///		Configuration of the LEDs and the button of the plug, as returned by PLUGS_UI.GetConfig.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/Devices/Gen3/ShellyPlugSG3#configuration
/// </summary>
public class PlugsUiConfig
{
	/// <summary>
	///		Configuration of the LEDs.
	/// </summary>
	[JsonPropertyName("leds")]
	public PlugsUiConfigLeds Leds { get; set; } = new PlugsUiConfigLeds();

	/// <summary>
	///		Configuration of the button.
	/// </summary>
	[JsonPropertyName("controls")]
	public PlugsUiConfigControls Controls { get; set; } = new PlugsUiConfigControls();
}
