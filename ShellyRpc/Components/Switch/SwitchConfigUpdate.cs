using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Switch;

/// <summary>
///		Changes to the configuration of a Switch component instance, as taken by Switch.SetConfig.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Switch#configuration
/// </summary>
public class SwitchConfigUpdate
{
	/// <summary>
	///		Name of the switch instance, <c>null</c> removes it.
	/// </summary>
	[JsonPropertyName("name")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> Name { get; set; }

	/// <summary>
	///		Mode of the associated input: <c>momentary</c>, <c>follow</c>, <c>flip</c>, <c>detached</c>, <c>cycle</c> or
	///		<c>activate</c>. Only supported by devices with an input.
	/// </summary>
	[JsonPropertyName("in_mode")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string> InputMode { get; set; }

	/// <summary>
	///		<c>true</c> to ignore all changes of the physical input, <c>false</c> otherwise. Only supported by devices
	///		with an input.
	/// </summary>
	[JsonPropertyName("in_locked")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> InputLocked { get; set; }

	/// <summary>
	///		Output state applied on power on: <c>off</c>, <c>on</c>, <c>restore_last</c> or <c>match_input</c>.
	/// </summary>
	[JsonPropertyName("initial_state")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string> InitialState { get; set; }

	/// <summary>
	///		<c>true</c> to enable the "Automatic ON" function, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("auto_on")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> AutoOn { get; set; }

	/// <summary>
	///		Seconds to pass until the component is switched back on.
	/// </summary>
	[JsonPropertyName("auto_on_delay")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<double> AutoOnDelay { get; set; }

	/// <summary>
	///		<c>true</c> to enable the "Automatic OFF" function, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("auto_off")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> AutoOff { get; set; }

	/// <summary>
	///		Seconds to pass until the component is switched back off.
	/// </summary>
	[JsonPropertyName("auto_off_delay")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<double> AutoOffDelay { get; set; }

	/// <summary>
	///		<c>true</c> to enable the power-restore delay, <c>false</c> otherwise. Available since firmware 2.2.0.
	/// </summary>
	[JsonPropertyName("power_restore_delay_enable")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> PowerRestoreDelayEnabled { get; set; }

	/// <summary>
	///		Seconds to wait after a power-loss cold boot before applying the initial state, from 1 to 600. <c>null</c>
	///		resets it to the default. Available since firmware 2.2.0.
	/// </summary>
	[JsonPropertyName("power_restore_delay")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<double?> PowerRestoreDelay { get; set; }

	/// <summary>
	///		<c>true</c> to restore the output state after an overvoltage or undervoltage error clears, <c>false</c>
	///		otherwise.
	/// </summary>
	[JsonPropertyName("autorecover_voltage_errors")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> AutorecoverVoltageErrors { get; set; }

	/// <summary>
	///		Id of the Input component that controls the switch. Only supported by Pro1, Pro1PM and 1LG3 devices.
	/// </summary>
	[JsonPropertyName("input_id")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<int> InputId { get; set; }

	/// <summary>
	///		Limit in watts over which an overpower condition occurs, <c>null</c> resets it to the default.
	/// </summary>
	[JsonPropertyName("power_limit")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<double?> PowerLimit { get; set; }

	/// <summary>
	///		Limit in volts over which an overvoltage condition occurs, <c>null</c> resets it to the default.
	/// </summary>
	[JsonPropertyName("voltage_limit")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<double?> VoltageLimit { get; set; }

	/// <summary>
	///		Limit in volts under which an undervoltage condition occurs. <c>0</c> disables it, <c>null</c> resets it to
	///		the default.
	/// </summary>
	[JsonPropertyName("undervoltage_limit")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<double?> UndervoltageLimit { get; set; }

	/// <summary>
	///		Limit in amperes over which an overcurrent condition occurs, <c>null</c> resets it to the default.
	/// </summary>
	[JsonPropertyName("current_limit")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<double?> CurrentLimit { get; set; }

	/// <summary>
	///		<c>true</c> to reverse the measurement direction of active power and energy, <c>false</c> otherwise.
	///		Requires a restart.
	/// </summary>
	[JsonPropertyName("reverse")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> Reverse { get; set; }

	/// <summary>
	///		Changes to the configuration of the switch counters.
	/// </summary>
	[JsonPropertyName("counts")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public SwitchConfigCountsUpdate? Counts { get; set; }
}
