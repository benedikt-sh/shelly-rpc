using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Switch;

/// <summary>
///		Values of the counters of a Switch component instance before they were reset, as returned by
///		Switch.ResetCounters.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Switch#switchresetcounters
/// </summary>
public class SwitchResetCountersResult
{
	/// <summary>
	///		Total active energy in watt-hours. Only reported if the counter was reset.
	/// </summary>
	[JsonPropertyName("aenergy")]
	public SwitchResetCounter? ActiveEnergy { get; set; }

	/// <summary>
	///		Total returned active energy in watt-hours. Only reported if the counter was reset.
	/// </summary>
	[JsonPropertyName("ret_aenergy")]
	public SwitchResetCounter? ReturnedActiveEnergy { get; set; }

	/// <summary>
	///		Total time in seconds the switch was on. Only reported if the counter was reset.
	/// </summary>
	[JsonPropertyName("on_time")]
	public SwitchResetCounter? OnTime { get; set; }

	/// <summary>
	///		Total number of transitions from off to on. Only reported if the counter was reset.
	/// </summary>
	[JsonPropertyName("switch_on")]
	public SwitchResetCounter? SwitchOn { get; set; }

	/// <summary>
	///		Total time in seconds the switch was on above the active power threshold. Only reported if the counter was
	///		reset.
	/// </summary>
	[JsonPropertyName("on_above_thr")]
	public SwitchResetCounter? OnAboveThreshold { get; set; }
}
