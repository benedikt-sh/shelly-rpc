using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Switch;

/// <summary>
///		Configuration of the counters of a Switch component instance.
/// </summary>
public class SwitchConfigCounts
{
	/// <summary>
	///		<c>true</c> if the switch counters are enabled, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	public bool Enabled { get; set; }

	/// <summary>
	///		Active power threshold in watts above which <see cref="SwitchStatusCounts.OnAboveThreshold"/> increases.
	/// </summary>
	[JsonPropertyName("power_thr")]
	public double PowerThreshold { get; set; }
}
