using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Switch;

/// <summary>
///		Energy counter of a Switch component instance.
/// </summary>
public class SwitchStatusEnergy
{
	/// <summary>
	///		Total energy in watt-hours.
	/// </summary>
	[JsonPropertyName("total")]
	public double Total { get; set; }

	/// <summary>
	///		Energy in milliwatt-hours for each of the last three complete minutes. The first element is the minute
	///		preceding <see cref="MinuteTimestamp"/>. Only reported if the device clock is synced.
	/// </summary>
	[JsonPropertyName("by_minute")]
	public double[]? ByMinute { get; set; }

	/// <summary>
	///		Unix timestamp (UTC) of the start of the current minute.
	/// </summary>
	[JsonPropertyName("minute_ts")]
	public long MinuteTimestamp { get; set; }
}
