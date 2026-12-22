using System.Text.Json;

namespace ShellyRpc.Components.PlugsUi;

internal sealed class PlugsUiClient(RpcHttpClient httpClient)
	: IPlugsUiClient
{
	private const string GetPlugsUiStatusRoute = "/rpc/PLUGS_UI.GetStatus";

	private const string GetPlugsUiConfigRoute = "/rpc/PLUGS_UI.GetConfig";

	private const string SetPlugsUiConfigRoute = "/rpc/PLUGS_UI.SetConfig";

	/// <inheritdoc />
	public async Task<PlugsUiStatus> GetPlugsUiStatusAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetPlugsUiStatusRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.PlugsUiStatus
			)
			?? throw new DeserializationException(GetPlugsUiStatusRoute);
	}

	/// <inheritdoc />
	public async Task<PlugsUiConfig> GetPlugsUiConfigAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetPlugsUiConfigRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.PlugsUiConfig
			)
			?? throw new DeserializationException(GetPlugsUiConfigRoute);
	}

	/// <inheritdoc />
	public async Task<SetConfigResult> SetPlugsUiConfigAsync(
		PlugsUiConfigUpdate config,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				SetPlugsUiConfigRoute,
				new PlugsUiSetConfigParameters
				{
					Config = config,
				},
				ShellyRpcJsonSerializerContext.Default.PlugsUiSetConfigParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.SetConfigResult
			)
			?? throw new DeserializationException(SetPlugsUiConfigRoute);
	}
}
