using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Kvs;

/// <summary>
///		Item of the key-value store.
/// </summary>
public class KvsItem
{
	/// <summary>
	///		Key of the item.
	/// </summary>
	[JsonPropertyName("key")]
	public string Key { get; set; } = string.Empty;

	/// <summary>
	///		Hash of the item, changes with its value.
	/// </summary>
	[JsonPropertyName("etag")]
	public string Etag { get; set; } = string.Empty;

	/// <summary>
	///		Value of the item.
	/// </summary>
	[JsonPropertyName("value")]
	public JsonNode? Value { get; set; }
}
