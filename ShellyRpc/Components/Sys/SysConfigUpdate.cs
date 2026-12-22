using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Changes to the configuration of the device system, as taken by Sys.SetConfig.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Sys#configuration
/// </summary>
public class SysConfigUpdate
{
	/// <summary>
	///		Changes to the information about the device.
	/// </summary>
	[JsonPropertyName("device")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public SysConfigDeviceUpdate? Device { get; set; }

	/// <summary>
	///		Changes to the location of the device.
	/// </summary>
	[JsonPropertyName("location")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public SysConfigLocationUpdate? Location { get; set; }

	/// <summary>
	///		Changes to the configuration of the debug logs.
	/// </summary>
	[JsonPropertyName("debug")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public SysConfigDebugUpdate? Debug { get; set; }

	/// <summary>
	///		Data of the user interface.
	/// </summary>
	[JsonPropertyName("ui_data")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<JsonObject?> UiData { get; set; }

	/// <summary>
	///		Changes to the configuration of the RPC over UDP.
	/// </summary>
	[JsonPropertyName("rpc_udp")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public SysConfigRpcUdpUpdate? RpcUdp { get; set; }

	/// <summary>
	///		Changes to the configuration of the time server.
	/// </summary>
	[JsonPropertyName("sntp")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public SysConfigSntpUpdate? Sntp { get; set; }
}
