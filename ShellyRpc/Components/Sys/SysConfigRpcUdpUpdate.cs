using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Changes to the configuration of the RPC over UDP.
/// </summary>
public class SysConfigRpcUdpUpdate
{
	/// <summary>
	///		Address to send the notifications to, <c>null</c> disables them.
	/// </summary>
	[JsonPropertyName("dst_addr")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> DestinationAddress { get; set; }

	/// <summary>
	///		Port for inbound requests, <c>null</c> disables them. Requires a restart.
	/// </summary>
	[JsonPropertyName("listen_port")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<int?> ListenPort { get; set; }
}
