using System.Text.Json;

namespace ShellyRpc.Components.WiFi;

internal sealed class WiFiClient(RpcHttpClient httpClient)
	: IWiFiClient
{
	private const string GetWiFiStatusRoute = "/rpc/WiFi.GetStatus";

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
}
