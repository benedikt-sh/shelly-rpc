using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

internal sealed class SysUploadBackupParameters
{
	[JsonPropertyName("offset")]
	public long Offset { get; set; }

	[JsonPropertyName("data")]
	public byte[] Data { get; set; } = [];

	[JsonPropertyName("final")]
	public bool Final { get; set; }
}
