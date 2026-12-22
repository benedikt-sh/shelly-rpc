using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Configuration of the debug logs of the device.
/// </summary>
public class SysConfigDebug
{
	/// <summary>
	///		Configuration of the logs streamed over MQTT.
	/// </summary>
	[JsonPropertyName("mqtt")]
	public SysConfigDebugLog Mqtt { get; set; } = new SysConfigDebugLog();

	/// <summary>
	///		Configuration of the logs streamed over websocket.
	/// </summary>
	[JsonPropertyName("websocket")]
	public SysConfigDebugLog Websocket { get; set; } = new SysConfigDebugLog();

	/// <summary>
	///		Configuration of the logs streamed over UDP.
	/// </summary>
	[JsonPropertyName("udp")]
	public SysConfigDebugUdp Udp { get; set; } = new SysConfigDebugUdp();

	/// <summary>
	///		Configuration of the log files stored on the device. Not reported by every device.
	/// </summary>
	[JsonPropertyName("file_log")]
	public SysConfigDebugLog? FileLog { get; set; }
}
