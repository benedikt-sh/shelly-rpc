using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

internal sealed class SysRestoreBackupParameters
{
	[JsonPropertyName("key")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Key { get; set; }
}
