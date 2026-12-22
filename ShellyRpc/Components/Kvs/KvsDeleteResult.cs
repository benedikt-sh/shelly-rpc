using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Kvs;

/// <summary>
///		Result of the deletion of an item, as returned by KVS.Delete.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/KVS#kvsdelete
/// </summary>
public class KvsDeleteResult
{
	/// <summary>
	///		Revision number of the store after the deletion.
	/// </summary>
	[JsonPropertyName("rev")]
	public int Revision { get; set; }
}
