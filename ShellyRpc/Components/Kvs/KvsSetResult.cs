using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Kvs;

/// <summary>
///		Result of a change of an item, as returned by KVS.Set.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/KVS#kvsset
/// </summary>
public class KvsSetResult
{
	/// <summary>
	///		Hash of the changed item.
	/// </summary>
	[JsonPropertyName("etag")]
	public string Etag { get; set; } = string.Empty;

	/// <summary>
	///		Revision number of the store after the change.
	/// </summary>
	[JsonPropertyName("rev")]
	public int Revision { get; set; }
}
