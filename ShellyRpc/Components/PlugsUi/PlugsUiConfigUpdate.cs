using System.Text.Json.Serialization;

namespace ShellyRpc.Components.PlugsUi;

/// <summary>
///		Changes to the configuration of the LEDs and the button of the plug, as taken by PLUGS_UI.SetConfig.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/Devices/Gen3/ShellyPlugSG3#configuration
/// </summary>
public class PlugsUiConfigUpdate
{
	/// <summary>
	///		Changes to the configuration of the LEDs.
	/// </summary>
	[JsonPropertyName("leds")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public PlugsUiConfigLedsUpdate? Leds { get; set; }

	/// <summary>
	///		Changes to the configuration of the button.
	/// </summary>
	[JsonPropertyName("controls")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public PlugsUiConfigControlsUpdate? Controls { get; set; }
}
