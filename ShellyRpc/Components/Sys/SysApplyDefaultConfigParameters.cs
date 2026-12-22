using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

internal sealed class SysApplyDefaultConfigParameters
{
	[JsonPropertyName("password")]
	public string Password { get; set; } = string.Empty;

	[JsonPropertyName("key")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Key { get; set; }
}
