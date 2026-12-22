using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Changes to the configuration of the time server of the device.
/// </summary>
public class SysConfigSntpUpdate
{
	/// <summary>
	///		Host of the time server, optionally with a port.
	/// </summary>
	[JsonPropertyName("server")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string> Server { get; set; }
}
