using System.Text.Json;
using System.Text.Json.Nodes;

namespace ShellyRpc.Components.Kvs;

internal sealed class KvsClient(RpcHttpClient httpClient)
	: IKvsClient
{
	private const string GetKvsItemRoute = "/rpc/KVS.Get?key={0}";

	private const string GetManyKvsItemsRoute = "/rpc/KVS.GetMany?match={0}&offset={1}";

	private const string ListKvsKeysRoute = "/rpc/KVS.List?match={0}";

	private const string SetKvsItemRoute = "/rpc/KVS.Set";

	private const string DeleteKvsItemRoute = "/rpc/KVS.Delete";

	/// <inheritdoc />
	public async Task<KvsGetResult> GetKvsItemAsync(
		string key,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetKvsItemRoute.Replace(
					"{0}",
					RpcHttpClient.ToQueryValue(key, ShellyRpcJsonSerializerContext.Default.String)
				),
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.KvsGetResult
			)
			?? throw new DeserializationException(GetKvsItemRoute);
	}

	/// <inheritdoc />
	public async Task<KvsItems> GetManyKvsItemsAsync(
		string match = "*",
		int offset = 0,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetManyKvsItemsRoute
					.Replace("{0}", RpcHttpClient.ToQueryValue(match, ShellyRpcJsonSerializerContext.Default.String))
					.Replace("{1}", offset.ToString()),
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.KvsItems
			)
			?? throw new DeserializationException(GetManyKvsItemsRoute);
	}

	/// <inheritdoc />
	public async Task<KvsKeys> ListKvsKeysAsync(
		string match = "*",
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				ListKvsKeysRoute.Replace(
					"{0}",
					RpcHttpClient.ToQueryValue(match, ShellyRpcJsonSerializerContext.Default.String)
				),
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.KvsKeys
			)
			?? throw new DeserializationException(ListKvsKeysRoute);
	}

	/// <inheritdoc />
	public async Task<KvsSetResult> SetKvsItemAsync(
		string key,
		JsonNode? value,
		string? etag = null,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				SetKvsItemRoute,
				new KvsSetParameters
				{
					Key   = key,
					Value = value,
					Etag  = etag,
				},
				ShellyRpcJsonSerializerContext.Default.KvsSetParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.KvsSetResult
			)
			?? throw new DeserializationException(SetKvsItemRoute);
	}

	/// <inheritdoc />
	public async Task<KvsDeleteResult> DeleteKvsItemAsync(
		string key,
		string? etag = null,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				DeleteKvsItemRoute,
				new KvsDeleteParameters
				{
					Key  = key,
					Etag = etag,
				},
				ShellyRpcJsonSerializerContext.Default.KvsDeleteParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.KvsDeleteResult
			)
			?? throw new DeserializationException(DeleteKvsItemRoute);
	}
}
