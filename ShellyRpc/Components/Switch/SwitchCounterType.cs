using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Switch;

/// <summary>
///		Counter of a Switch component instance, as accepted by Switch.ResetCounters.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Switch#switchresetcounters
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<SwitchCounterType>))]
public enum SwitchCounterType
{
	/// <summary>
	///		Total active energy.
	/// </summary>
	[JsonStringEnumMemberName("aenergy")]
	ActiveEnergy,

	/// <summary>
	///		Total returned active energy.
	/// </summary>
	[JsonStringEnumMemberName("ret_aenergy")]
	ReturnedActiveEnergy,

	/// <summary>
	///		Total time the switch was on.
	/// </summary>
	[JsonStringEnumMemberName("on_time")]
	OnTime,

	/// <summary>
	///		Total number of transitions from off to on.
	/// </summary>
	[JsonStringEnumMemberName("switch_on")]
	SwitchOn,

	/// <summary>
	///		Total time the switch was on above the active power threshold.
	/// </summary>
	[JsonStringEnumMemberName("on_above_thr")]
	OnAboveThreshold,
}
