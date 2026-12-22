using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

internal sealed class SysCreateBackupParameters
{
	[JsonPropertyName("encrypt")]
	public bool Encrypt { get; set; }
}
