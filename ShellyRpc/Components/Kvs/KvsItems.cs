using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Kvs;

/// <summary>
///		Items of the key-value store, as returned by KVS.GetMany.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/KVS#kvsgetmany
/// </summary>
public class KvsItems
{
	/// <summary>
	///		Items that match the pattern.
	/// </summary>
	[JsonPropertyName("items")]
	public KvsItem[] Items { get; set; } = [];

	/// <summary>
	///		Index of the first item in the response.
	/// </summary>
	[JsonPropertyName("offset")]
	public int Offset { get; set; }

	/// <summary>
	///		Total number of items that match the pattern.
	/// </summary>
	[JsonPropertyName("total")]
	public int Total { get; set; }
}
