using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Configuration of a debug log of the device.
/// </summary>
public class SysConfigDebugLog
{
	/// <summary>
	///		<c>true</c> if the log is enabled, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	public bool Enabled { get; set; }
}
