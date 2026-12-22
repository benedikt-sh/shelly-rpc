using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Switch;

/// <summary>
///		Changes to the configuration of the counters of a Switch component instance.
/// </summary>
public class SwitchConfigCountsUpdate
{
	/// <summary>
	///		<c>true</c> to enable the switch counters, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> Enabled { get; set; }

	/// <summary>
	///		Active power threshold in watts above which <see cref="SwitchStatusCounts.OnAboveThreshold"/> increases.
	/// </summary>
	[JsonPropertyName("power_thr")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<double> PowerThreshold { get; set; }
}
