using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Switch;

/// <summary>
///		Configuration of a Switch component instance, as returned by Switch.GetConfig.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Switch#configuration
/// </summary>
public class SwitchConfig
{
	/// <summary>
	///		Id of the Switch component instance.
	/// </summary>
	[JsonPropertyName("id")]
	public int Id { get; set; }

	/// <summary>
	///		Name of the switch instance, <c>null</c> if no name is set.
	/// </summary>
	[JsonPropertyName("name")]
	public string? Name { get; set; }

	/// <summary>
	///		Mode of the associated input: <c>momentary</c>, <c>follow</c>, <c>flip</c>, <c>detached</c>,
	///		<c>cycle</c> or <c>activate</c>. Only reported by devices with an input.
	/// </summary>
	[JsonPropertyName("in_mode")]
	public string? InputMode { get; set; }

	/// <summary>
	///		<c>true</c> if all changes of the physical input are ignored, <c>false</c> otherwise. Only reported by
	///		devices with an input.
	/// </summary>
	[JsonPropertyName("in_locked")]
	public bool? InputLocked { get; set; }

	/// <summary>
	///		Output state applied on power on: <c>off</c>, <c>on</c>, <c>restore_last</c> or <c>match_input</c>.
	/// </summary>
	[JsonPropertyName("initial_state")]
	public string InitialState { get; set; } = string.Empty;

	/// <summary>
	///		<c>true</c> if the "Automatic ON" function is enabled, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("auto_on")]
	public bool AutoOn { get; set; }

	/// <summary>
	///		Seconds to pass until the component is switched back on.
	/// </summary>
	[JsonPropertyName("auto_on_delay")]
	public double AutoOnDelay { get; set; }

	/// <summary>
	///		<c>true</c> if the "Automatic OFF" function is enabled, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("auto_off")]
	public bool AutoOff { get; set; }

	/// <summary>
	///		Seconds to pass until the component is switched back off.
	/// </summary>
	[JsonPropertyName("auto_off_delay")]
	public double AutoOffDelay { get; set; }

	/// <summary>
	///		<c>true</c> if the power-restore delay is enabled, <c>false</c> otherwise. Available since firmware
	///		2.2.0.
	/// </summary>
	[JsonPropertyName("power_restore_delay_enable")]
	public bool? PowerRestoreDelayEnabled { get; set; }

	/// <summary>
	///		Seconds to wait after a power-loss cold boot before applying the initial state, from 1 to 600.
	///		Only engages when <see cref="PowerRestoreDelayEnabled"/> is <c>true</c> and the boot action would
	///		turn the output on. Available since firmware 2.2.0.
	/// </summary>
	[JsonPropertyName("power_restore_delay")]
	public double? PowerRestoreDelay { get; set; }

	/// <summary>
	///		<c>true</c> if the output state is restored after an overvoltage or undervoltage error clears,
	///		<c>false</c> otherwise. Not reported by every device.
	/// </summary>
	[JsonPropertyName("autorecover_voltage_errors")]
	public bool? AutorecoverVoltageErrors { get; set; }

	/// <summary>
	///		Id of the Input component that controls the switch. Only reported by Pro1, Pro1PM and 1LG3 devices.
	/// </summary>
	[JsonPropertyName("input_id")]
	public int? InputId { get; set; }

	/// <summary>
	///		Limit in watts over which an overpower condition occurs. Only reported by devices with power
	///		metering.
	/// </summary>
	[JsonPropertyName("power_limit")]
	public double? PowerLimit { get; set; }

	/// <summary>
	///		Limit in volts over which an overvoltage condition occurs. Only reported by devices with power
	///		metering.
	/// </summary>
	[JsonPropertyName("voltage_limit")]
	public double? VoltageLimit { get; set; }

	/// <summary>
	///		Limit in volts under which an undervoltage condition occurs, <c>0</c> disables it. Only reported by
	///		devices with power metering.
	/// </summary>
	[JsonPropertyName("undervoltage_limit")]
	public double? UndervoltageLimit { get; set; }

	/// <summary>
	///		Limit in amperes over which an overcurrent condition occurs. Only reported by devices with power
	///		metering.
	/// </summary>
	[JsonPropertyName("current_limit")]
	public double? CurrentLimit { get; set; }

	/// <summary>
	///		<c>true</c> if the measurement direction of active power and energy is reversed, <c>false</c>
	///		otherwise. Only reported by devices that can measure returned energy.
	/// </summary>
	[JsonPropertyName("reverse")]
	public bool? Reverse { get; set; }

	/// <summary>
	///		Configuration of the switch counters. Not reported by every device.
	/// </summary>
	[JsonPropertyName("counts")]
	public SwitchConfigCounts? Counts { get; set; }
}
