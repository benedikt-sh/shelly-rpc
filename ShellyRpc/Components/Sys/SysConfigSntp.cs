using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Configuration of the time server of the device.
/// </summary>
public class SysConfigSntp
{
	/// <summary>
	///		Host of the time server, optionally with a port.
	/// </summary>
	[JsonPropertyName("server")]
	public string? Server { get; set; }
}
