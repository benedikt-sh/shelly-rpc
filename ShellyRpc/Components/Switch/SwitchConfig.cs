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
	///		Name of the switch instance. The device reports <c>null</c> if no name is set.
	/// </summary>
	[JsonPropertyName("name")]
	public string Name { get; set; } = string.Empty;

	/// <summary>
	///		<c>true</c> if the "Automatic ON" function is enabled, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("auto_on")]
	public bool AutoOn { get; set; }

	/// <summary>
	///		Seconds to pass until the component is switched back on.
	/// </summary>
	[JsonPropertyName("auto_on_delay")]
	public int AutoOnDelay { get; set; }

	/// <summary>
	///		<c>true</c> if the "Automatic OFF" function is enabled, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("auto_off")]
	public bool AutoOff { get; set; }

	/// <summary>
	///		Seconds to pass until the component is switched back off.
	/// </summary>
	[JsonPropertyName("auto_off_delay")]
	public int AutoOffDelay { get; set; }

	/// <summary>
	///		<c>true</c> if the power-restore delay is enabled, <c>false</c> otherwise. Defaults to <c>false</c>.
	///		Available since firmware 2.2.0.
	/// </summary>
	[JsonPropertyName("power_restore_delay_enable")]
	public bool PowerRestoreDelayEnabled { get; set; }

	/// <summary>
	///		Seconds to wait after a power-loss cold boot before applying the initial state, from 1 to 600.
	///		Defaults to 60. Only engages when <see cref="PowerRestoreDelayEnabled"/> is <c>true</c> and the
	///		boot action would turn the output on. Available since firmware 2.2.0.
	/// </summary>
	[JsonPropertyName("power_restore_delay")]
	public int PowerRestoreDelay { get; set; }

	/// <summary>
	///		Limit in watts over which an overpower condition occurs. Only reported by devices with power
	///		metering.
	/// </summary>
	[JsonPropertyName("power_limit")]
	public int PowerLimit { get; set; }

	/// <summary>
	///		Limit in volts over which an overvoltage condition occurs. Only reported by devices with power
	///		metering.
	/// </summary>
	[JsonPropertyName("voltage_limit")]
	public int VoltageLimit { get; set; }

	/// <summary>
	///		Limit in volts under which an undervoltage condition occurs, <c>0</c> disables it. Only reported by
	///		devices with power metering.
	/// </summary>
	[JsonPropertyName("undervoltage_limit")]
	public int UndervoltageLimit { get; set; }

	/// <summary>
	///		Limit in amperes over which an overcurrent condition occurs. Only reported by devices with power
	///		metering.
	/// </summary>
	[JsonPropertyName("current_limit")]
	public int CurrentLimit { get; set; }
}
