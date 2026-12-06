using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Switch;

/// <summary>
///		Lifecycle statistics of a Switch component instance.
/// </summary>
public class SwitchStatusCounts
{
	/// <summary>
	///		Total accumulated on time in minutes.
	/// </summary>
	[JsonPropertyName("on_time")]
	public long OnTime { get; set; }

	/// <summary>
	///		Unix timestamp (UTC) of the last reset of <see cref="OnTime"/>.
	/// </summary>
	[JsonPropertyName("on_time_rst_ts")]
	public long OnTimeResetTimestamp { get; set; }

	/// <summary>
	///		Total accumulated number of off-to-on cycles.
	/// </summary>
	[JsonPropertyName("switch_on")]
	public long SwitchOn { get; set; }

	/// <summary>
	///		Unix timestamp (UTC) of the last reset of <see cref="SwitchOn"/>.
	/// </summary>
	[JsonPropertyName("switch_on_rst_ts")]
	public long SwitchOnResetTimestamp { get; set; }

	/// <summary>
	///		Total accumulated on time in minutes while the active power was above the configured threshold.
	/// </summary>
	[JsonPropertyName("on_above_thr")]
	public long OnAboveThreshold { get; set; }

	/// <summary>
	///		Unix timestamp (UTC) of the last reset of <see cref="OnAboveThreshold"/>.
	/// </summary>
	[JsonPropertyName("on_above_thr_rst_ts")]
	public long OnAboveThresholdResetTimestamp { get; set; }
}
