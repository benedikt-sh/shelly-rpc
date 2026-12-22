using System.Text.Json.Serialization;

namespace ShellyRpc.Components.PlugsUi;

/// <summary>
///		Color of the LEDs of the plug.
/// </summary>
public class PlugsUiConfigColor
{
	/// <summary>
	///		Red, green and blue values from 0 to 100.
	/// </summary>
	[JsonPropertyName("rgb")]
	public double[]? Rgb { get; set; }

	/// <summary>
	///		Brightness from 0 to 100.
	/// </summary>
	[JsonPropertyName("brightness")]
	public double Brightness { get; set; }
}
