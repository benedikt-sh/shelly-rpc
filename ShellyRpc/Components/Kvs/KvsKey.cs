using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Kvs;

/// <summary>
///		Key of the key-value store.
/// </summary>
public class KvsKey
{
	/// <summary>
	///		Hash of the item, changes with its value.
	/// </summary>
	[JsonPropertyName("etag")]
	public string Etag { get; set; } = string.Empty;
}
