using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

internal sealed class SysClearDefaultConfigParameters
{
	[JsonPropertyName("password")]
	public string Password { get; set; } = string.Empty;
}
