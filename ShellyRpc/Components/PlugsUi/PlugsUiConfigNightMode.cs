using System.Text.Json.Serialization;

namespace ShellyRpc.Components.PlugsUi;

/// <summary>
///		Configuration of the night mode of the LEDs of the plug.
/// </summary>
public class PlugsUiConfigNightMode
{
	/// <summary>
	///		<c>true</c> if the night mode is enabled, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	public bool Enabled { get; set; }

	/// <summary>
	///		Brightness from 0 to 100.
	/// </summary>
	[JsonPropertyName("brightness")]
	public double Brightness { get; set; }

	/// <summary>
	///		Start and end of the night mode in the format <c>HH:MM</c>.
	/// </summary>
	[JsonPropertyName("active_between")]
	public string[] ActiveBetween { get; set; } = [];
}
