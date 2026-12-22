using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Configuration of the device system, as returned by Sys.GetConfig.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Sys#configuration
/// </summary>
public class SysConfig
{
	/// <summary>
	///		Information about the device.
	/// </summary>
	[JsonPropertyName("device")]
	public SysConfigDevice Device { get; set; } = new SysConfigDevice();

	/// <summary>
	///		Location of the device.
	/// </summary>
	[JsonPropertyName("location")]
	public SysConfigLocation Location { get; set; } = new SysConfigLocation();

	/// <summary>
	///		Configuration of the debug logs.
	/// </summary>
	[JsonPropertyName("debug")]
	public SysConfigDebug Debug { get; set; } = new SysConfigDebug();

	/// <summary>
	///		Data of the user interface.
	/// </summary>
	[JsonPropertyName("ui_data")]
	public JsonObject? UiData { get; set; }

	/// <summary>
	///		Configuration of the RPC over UDP.
	/// </summary>
	[JsonPropertyName("rpc_udp")]
	public SysConfigRpcUdp RpcUdp { get; set; } = new SysConfigRpcUdp();

	/// <summary>
	///		Configuration of the time server.
	/// </summary>
	[JsonPropertyName("sntp")]
	public SysConfigSntp Sntp { get; set; } = new SysConfigSntp();

	/// <summary>
	///		Configuration revision number, incremented with every configuration change.
	/// </summary>
	[JsonPropertyName("cfg_rev")]
	public int ConfigRevision { get; set; }
}
