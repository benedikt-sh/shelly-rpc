using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Switch;

/// <summary>
///		Temperature information of a Switch component instance.
/// </summary>
public class SwitchStatusTemperature
{
	/// <summary>
	///		Temperature in degrees Celsius. The device reports <c>null</c> if the temperature is out of the
	///		measurement range.
	/// </summary>
	[JsonPropertyName("tC")]
	public double Celsius { get; set; }
}
