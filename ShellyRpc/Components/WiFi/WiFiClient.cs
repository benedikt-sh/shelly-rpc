using System.Text.Json;

namespace ShellyRpc.Components.WiFi;

internal sealed class WiFiClient(RpcHttpClient httpClient)
	: IWiFiClient
{
	private const string GetWiFiStatusRoute = "/rpc/WiFi.GetStatus";

	private const string GetWiFiConfigRoute = "/rpc/WiFi.GetConfig";

	private const string SetWiFiConfigRoute = "/rpc/WiFi.SetConfig";

	private const string ScanRoute = "/rpc/WiFi.Scan";

	private const string ListAccessPointClientsRoute = "/rpc/WiFi.ListAPClients";

	/// <inheritdoc />
	public async Task<WiFiStatus> GetWiFiStatusAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetWiFiStatusRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.WiFiStatus
			)
			?? throw new DeserializationException(GetWiFiStatusRoute);
	}

	/// <inheritdoc />
	public async Task<WiFiConfig> GetWiFiConfigAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetWiFiConfigRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.WiFiConfig
			)
			?? throw new DeserializationException(GetWiFiConfigRoute);
	}

	/// <inheritdoc />
	public async Task<SetConfigResult> SetWiFiConfigAsync(
		WiFiConfigUpdate config,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				SetWiFiConfigRoute,
				new WiFiSetConfigParameters
				{
					Config = config,
				},
				ShellyRpcJsonSerializerContext.Default.WiFiSetConfigParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.SetConfigResult
			)
			?? throw new DeserializationException(SetWiFiConfigRoute);
	}

	/// <inheritdoc />
	public async Task<WiFiScanResult> ScanAsync(
		TimeSpan? requestTimeout = null,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				ScanRoute,
				requestTimeout,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.WiFiScanResult
			)
			?? throw new DeserializationException(ScanRoute);
	}

	/// <inheritdoc />
	public async Task<WiFiAccessPointClients> ListAccessPointClientsAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				ListAccessPointClientsRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.WiFiAccessPointClients
			)
			?? throw new DeserializationException(ListAccessPointClientsRoute);
	}
}
