using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Switch;

/// <summary>
///		Status of a Switch component instance, as returned by Switch.GetStatus.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Switch#status
/// </summary>
public class SwitchStatus
{
	/// <summary>
	///		Id of the Switch component instance.
	/// </summary>
	[JsonPropertyName("id")]
	public int Id { get; set; }

	/// <summary>
	///		Source of the last command, for example <c>init</c>, <c>WS_in</c> or <c>http</c>.
	/// </summary>
	[JsonPropertyName("source")]
	public string Source { get; set; } = string.Empty;

	/// <summary>
	///		Tag identifying the origin of the last state change, <c>null</c> if none is set.
	/// </summary>
	[JsonPropertyName("tag")]
	public string? Tag { get; set; }

	/// <summary>
	///		<c>true</c> if the output channel is currently on, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("output")]
	public bool Output { get; set; }

	/// <summary>
	///		Unix timestamp (UTC) of the start of the timer. Only reported while a timer is running.
	/// </summary>
	[JsonPropertyName("timer_started_at")]
	public double? TimerStartedAt { get; set; }

	/// <summary>
	///		Duration of the timer in seconds. Only reported while a timer is running.
	/// </summary>
	[JsonPropertyName("timer_duration")]
	public double? TimerDuration { get; set; }

	/// <summary>
	///		Type of the running timer: <c>auto_on</c>, <c>auto_off</c>, <c>power_restore_delay</c> or
	///		<c>toggle_after</c>. Only reported while a timer is running.
	/// </summary>
	[JsonPropertyName("timer_type")]
	public string? TimerType { get; set; }

	/// <summary>
	///		Last measured instantaneous active power in watts delivered to the attached load.
	///		Only reported by devices with power metering.
	/// </summary>
	[JsonPropertyName("apower")]
	public double? Power { get; set; }

	/// <summary>
	///		Last measured voltage in volts. Only reported by devices with power metering.
	/// </summary>
	[JsonPropertyName("voltage")]
	public double? Voltage { get; set; }

	/// <summary>
	///		Last measured current in amperes. Only reported by devices with power metering.
	/// </summary>
	[JsonPropertyName("current")]
	public double? Current { get; set; }

	/// <summary>
	///		Last measured power factor. Not reported by every device.
	/// </summary>
	[JsonPropertyName("pf")]
	public double? PowerFactor { get; set; }

	/// <summary>
	///		Last measured network frequency in hertz. Not reported by every device.
	/// </summary>
	[JsonPropertyName("freq")]
	public double? Frequency { get; set; }

	/// <summary>
	///		Active energy counter. Includes returned energy as well. Only reported by devices with power metering.
	/// </summary>
	[JsonPropertyName("aenergy")]
	public SwitchStatusEnergy? ActiveEnergy { get; set; }

	/// <summary>
	///		Returned active energy counter. Not reported by every device.
	/// </summary>
	[JsonPropertyName("ret_aenergy")]
	public SwitchStatusEnergy? ReturnedActiveEnergy { get; set; }

	/// <summary>
	///		Lifecycle statistics of the switch. Not reported by every device.
	/// </summary>
	[JsonPropertyName("counts")]
	public SwitchStatusCounts? Counts { get; set; }

	/// <summary>
	///		Temperature of the device. Not reported by every device.
	/// </summary>
	[JsonPropertyName("temperature")]
	public SwitchStatusTemperature? Temperature { get; set; }

	/// <summary>
	///		Error conditions currently present, for example <c>overtemp</c>, <c>overpower</c>, <c>overvoltage</c>
	///		or <c>undervoltage</c>. Empty if there is no error.
	/// </summary>
	[JsonPropertyName("errors")]
	public string[] Errors { get; set; } = [];
}
