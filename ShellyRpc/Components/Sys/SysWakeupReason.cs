using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Reason of the last wakeup of a battery-operated device.
/// </summary>
public class SysWakeupReason
{
	/// <summary>
	///		Boot type: <c>poweron</c>, <c>software_restart</c>, <c>deepsleep_wake</c>, <c>internal</c> or
	///		<c>unknown</c>.
	/// </summary>
	[JsonPropertyName("boot")]
	public string Boot { get; set; } = string.Empty;

	/// <summary>
	///		Wakeup cause: <c>button</c>, <c>usb</c>, <c>periodic</c>, <c>status_update</c>, <c>alarm</c>,
	///		<c>alarm_test</c> or <c>undefined</c>.
	/// </summary>
	[JsonPropertyName("cause")]
	public string Cause { get; set; } = string.Empty;
}
