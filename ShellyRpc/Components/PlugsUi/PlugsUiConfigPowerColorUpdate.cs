using System.Text.Json.Serialization;

namespace ShellyRpc.Components.PlugsUi;

/// <summary>
///		Changes to the brightness of the LEDs of the plug while they show the power consumption.
/// </summary>
public class PlugsUiConfigPowerColorUpdate
{
	/// <summary>
	///		Brightness from 0 to 100.
	/// </summary>
	[JsonPropertyName("brightness")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<double> Brightness { get; set; }
}
