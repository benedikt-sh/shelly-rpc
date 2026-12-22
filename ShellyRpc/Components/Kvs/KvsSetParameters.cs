using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Kvs;

internal sealed class KvsSetParameters
{
	[JsonPropertyName("key")]
	public string Key { get; set; } = string.Empty;

	[JsonPropertyName("value")]
	public JsonNode? Value { get; set; }

	[JsonPropertyName("etag")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Etag { get; set; }
}
