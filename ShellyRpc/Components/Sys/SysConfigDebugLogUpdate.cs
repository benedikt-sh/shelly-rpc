using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Changes to the configuration of a debug log of the device.
/// </summary>
public class SysConfigDebugLogUpdate
{
	/// <summary>
	///		<c>true</c> to enable the log, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> Enabled { get; set; }
}
