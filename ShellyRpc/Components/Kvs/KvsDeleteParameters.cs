using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Kvs;

internal sealed class KvsDeleteParameters
{
	[JsonPropertyName("key")]
	public string Key { get; set; } = string.Empty;

	[JsonPropertyName("etag")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Etag { get; set; }
}
