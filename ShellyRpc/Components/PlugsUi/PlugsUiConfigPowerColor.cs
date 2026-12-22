using System.Text.Json.Serialization;

namespace ShellyRpc.Components.PlugsUi;

/// <summary>
///		Brightness of the LEDs of the plug while they show the power consumption.
/// </summary>
public class PlugsUiConfigPowerColor
{
	/// <summary>
	///		Brightness from 0 to 100.
	/// </summary>
	[JsonPropertyName("brightness")]
	public double Brightness { get; set; }
}
