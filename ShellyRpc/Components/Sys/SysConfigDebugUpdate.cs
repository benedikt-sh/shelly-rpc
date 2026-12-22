using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Changes to the configuration of the debug logs of the device.
/// </summary>
public class SysConfigDebugUpdate
{
	/// <summary>
	///		Changes to the configuration of the logs streamed over MQTT.
	/// </summary>
	[JsonPropertyName("mqtt")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public SysConfigDebugLogUpdate? Mqtt { get; set; }

	/// <summary>
	///		Changes to the configuration of the logs streamed over websocket.
	/// </summary>
	[JsonPropertyName("websocket")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public SysConfigDebugLogUpdate? Websocket { get; set; }

	/// <summary>
	///		Changes to the configuration of the logs streamed over UDP.
	/// </summary>
	[JsonPropertyName("udp")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public SysConfigDebugUdpUpdate? Udp { get; set; }

	/// <summary>
	///		Changes to the configuration of the log files stored on the device.
	/// </summary>
	[JsonPropertyName("file_log")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public SysConfigDebugLogUpdate? FileLog { get; set; }
}
