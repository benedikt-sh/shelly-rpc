using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Configuration of the RPC over UDP.
/// </summary>
public class SysConfigRpcUdp
{
	/// <summary>
	///		Address the notifications are sent to, <c>null</c> if disabled.
	/// </summary>
	[JsonPropertyName("dst_addr")]
	public string? DestinationAddress { get; set; }

	/// <summary>
	///		Port for inbound requests, <c>null</c> if disabled.
	/// </summary>
	[JsonPropertyName("listen_port")]
	public int? ListenPort { get; set; }
}
