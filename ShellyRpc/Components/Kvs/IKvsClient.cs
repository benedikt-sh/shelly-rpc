using System.Text.Json.Nodes;

namespace ShellyRpc.Components.Kvs;

public interface IKvsClient
{
	/// <summary>
	///		Implements the KVS.Get API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/KVS#kvsget
	/// </summary>
	/// <param name="key">The key of the item.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="KvsGetResult"/> encoded item.</returns>
	Task<KvsGetResult> GetKvsItemAsync(
		string key,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the KVS.GetMany API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/KVS#kvsgetmany
	/// </summary>
	/// <param name="match">The pattern of the keys: <c>*</c> matches any characters, <c>?</c> a single character, <c>,</c> separates alternatives.</param>
	/// <param name="offset">The index of the first item to return.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="KvsItems"/> encoded items that match the pattern.</returns>
	Task<KvsItems> GetManyKvsItemsAsync(
		string match = "*",
		int offset = 0,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the KVS.List API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/KVS#kvslist
	/// </summary>
	/// <param name="match">The pattern of the keys: <c>*</c> matches any characters, <c>?</c> a single character, <c>,</c> separates alternatives.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="KvsKeys"/> encoded keys that match the pattern.</returns>
	Task<KvsKeys> ListKvsKeysAsync(
		string match = "*",
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the KVS.Set API of the Shelly-RPC-API.
	///
	///		Adds the item if the key does not exist.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/KVS#kvsset
	/// </summary>
	/// <param name="key">The key of the item, up to 42 characters.</param>
	/// <param name="value">The value of the item, up to 253 characters.</param>
	/// <param name="etag">The expected etag of the item. The request fails if the item was changed since. Optional</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="KvsSetResult"/> encoded result of the change.</returns>
	Task<KvsSetResult> SetKvsItemAsync(
		string key,
		JsonNode? value,
		string? etag = null,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the KVS.Delete API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/KVS#kvsdelete
	/// </summary>
	/// <param name="key">The key of the item.</param>
	/// <param name="etag">The expected etag of the item. The request fails if the item was changed since. Optional</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="KvsDeleteResult"/> encoded result of the deletion.</returns>
	Task<KvsDeleteResult> DeleteKvsItemAsync(
		string key,
		string? etag = null,
		CancellationToken cancellationToken = default
	);
}
