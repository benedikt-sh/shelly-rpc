using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Changes to the configuration of the debug logs streamed over UDP.
/// </summary>
public class SysConfigDebugUdpUpdate
{
	/// <summary>
	///		Address to stream the logs to, <c>null</c> disables them.
	/// </summary>
	[JsonPropertyName("addr")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> Address { get; set; }
}
