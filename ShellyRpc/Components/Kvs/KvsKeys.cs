using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Kvs;

/// <summary>
///		Keys of the key-value store, as returned by KVS.List.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/KVS#kvslist
/// </summary>
public class KvsKeys
{
	/// <summary>
	///		Keys that match the pattern.
	/// </summary>
	[JsonPropertyName("keys")]
	public Dictionary<string, KvsKey> Keys { get; set; } = new Dictionary<string, KvsKey>();

	/// <summary>
	///		Revision number of the store.
	/// </summary>
	[JsonPropertyName("rev")]
	public int Revision { get; set; }
}
