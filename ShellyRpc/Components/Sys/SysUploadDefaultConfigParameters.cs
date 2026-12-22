using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

internal sealed class SysUploadDefaultConfigParameters
{
	[JsonPropertyName("password")]
	public string Password { get; set; } = string.Empty;

	[JsonPropertyName("offset")]
	public long Offset { get; set; }

	[JsonPropertyName("data")]
	public byte[] Data { get; set; } = [];

	[JsonPropertyName("final")]
	public bool Final { get; set; }
}
