using System.Text.Json;

namespace ShellyRpc.Components.Switch;

internal sealed class SwitchClient(RpcHttpClient httpClient)
	: ISwitchClient
{
	private const string GetSwitchStatusRoute = "/rpc/Switch.GetStatus?id={0}";

	private const string GetSwitchConfigRoute = "/rpc/Switch.GetConfig?id={0}";

	/// <inheritdoc />
	public async Task<SwitchStatus> GetSwitchStatusAsync(
		int switchComponentInstanceId = 0,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetSwitchStatusRoute.Replace(
					"{0}",
					switchComponentInstanceId.ToString()
				),
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.SwitchStatus
			)
			?? throw new DeserializationException(GetSwitchStatusRoute);
	}

	/// <inheritdoc />
	public async Task<SwitchConfig> GetSwitchConfigAsync(
		int switchComponentInstanceId = 0,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetSwitchConfigRoute.Replace(
					"{0}",
					switchComponentInstanceId.ToString()
				),
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.SwitchConfig
			)
			?? throw new DeserializationException(GetSwitchConfigRoute);
	}
}
