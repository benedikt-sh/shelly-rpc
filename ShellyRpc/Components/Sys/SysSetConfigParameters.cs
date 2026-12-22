using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

internal sealed class SysSetConfigParameters
{
	[JsonPropertyName("config")]
	public SysConfigUpdate Config { get; set; } = new SysConfigUpdate();
}
