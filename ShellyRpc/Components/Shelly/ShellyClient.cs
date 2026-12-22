using System.Text.Json;

namespace ShellyRpc.Components.Shelly;

internal sealed class ShellyClient(RpcHttpClient httpClient)
	: IShellyClient
{
	private const string GetDeviceInfoRoute = "/rpc/Shelly.GetDeviceInfo?ident={0}";

	/// <inheritdoc />
	public async Task<DeviceInfo> GetDeviceInfoAsync(
		bool includeExtraIdentifyingInformation = false,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetDeviceInfoRoute.Replace(
					"{0}",
					includeExtraIdentifyingInformation ? "true" : "false"
				),
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.DeviceInfo
			)
			?? throw new DeserializationException(GetDeviceInfoRoute);
	}
}
