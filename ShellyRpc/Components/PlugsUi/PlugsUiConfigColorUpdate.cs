using System.Text.Json.Serialization;

namespace ShellyRpc.Components.PlugsUi;

/// <summary>
///		Changes to a color of the LEDs of the plug.
/// </summary>
public class PlugsUiConfigColorUpdate
{
	/// <summary>
	///		Red, green and blue values from 0 to 100.
	/// </summary>
	[JsonPropertyName("rgb")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<double[]?> Rgb { get; set; }

	/// <summary>
	///		Brightness from 0 to 100.
	/// </summary>
	[JsonPropertyName("brightness")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<double> Brightness { get; set; }
}
