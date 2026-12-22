using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Kvs;

/// <summary>
///		Item of the key-value store, as returned by KVS.Get.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/KVS#kvsget
/// </summary>
public class KvsGetResult
{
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
