using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Configuration of the debug logs streamed over UDP.
/// </summary>
public class SysConfigDebugUdp
{
	/// <summary>
	///		Address the logs are streamed to, <c>null</c> if disabled.
	/// </summary>
	[JsonPropertyName("addr")]
	public string? Address { get; set; }
}
