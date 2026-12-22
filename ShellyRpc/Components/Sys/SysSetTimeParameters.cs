using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

internal sealed class SysSetTimeParameters
{
	[JsonPropertyName("unixtime")]
	public double UnixTime { get; set; }
}
