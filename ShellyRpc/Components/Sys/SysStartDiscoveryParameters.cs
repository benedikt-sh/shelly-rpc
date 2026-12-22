using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

internal sealed class SysStartDiscoveryParameters
{
	[JsonPropertyName("duration")]
	public int Duration { get; set; }
}
