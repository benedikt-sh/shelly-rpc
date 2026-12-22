using System.Text.Json;

namespace ShellyRpc.Components.Ws;

internal sealed class WsClient(RpcHttpClient httpClient)
	: IWsClient
{
	private const string GetWsStatusRoute = "/rpc/Ws.GetStatus";

	private const string GetWsConfigRoute = "/rpc/Ws.GetConfig";

	private const string SetWsConfigRoute = "/rpc/Ws.SetConfig";

	/// <inheritdoc />
	public async Task<WsStatus> GetWsStatusAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetWsStatusRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.WsStatus
			)
			?? throw new DeserializationException(GetWsStatusRoute);
	}

	/// <inheritdoc />
	public async Task<WsConfig> GetWsConfigAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetWsConfigRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.WsConfig
			)
			?? throw new DeserializationException(GetWsConfigRoute);
	}

	/// <inheritdoc />
	public async Task<SetConfigResult> SetWsConfigAsync(
		WsConfigUpdate config,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				SetWsConfigRoute,
				new WsSetConfigParameters
				{
					Config = config,
				},
				ShellyRpcJsonSerializerContext.Default.WsSetConfigParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.SetConfigResult
			)
			?? throw new DeserializationException(SetWsConfigRoute);
	}
}
