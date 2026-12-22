using System.Text.Json.Serialization;

namespace ShellyRpc.Components.PlugsUi;

/// <summary>
///		Changes to the configuration of the night mode of the LEDs of the plug.
/// </summary>
public class PlugsUiConfigNightModeUpdate
{
	/// <summary>
	///		<c>true</c> to enable the night mode, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> Enabled { get; set; }

	/// <summary>
	///		Brightness from 0 to 100.
	/// </summary>
	[JsonPropertyName("brightness")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<double> Brightness { get; set; }

	/// <summary>
	///		Start and end of the night mode in the format <c>HH:MM</c>.
	/// </summary>
	[JsonPropertyName("active_between")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string[]> ActiveBetween { get; set; }
}
