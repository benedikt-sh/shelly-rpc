using System.Text.Json;

namespace ShellyRpc.Components.Mqtt;

internal sealed class MqttClient(RpcHttpClient httpClient)
	: IMqttClient
{
	private const string GetMqttStatusRoute = "/rpc/MQTT.GetStatus";

	private const string GetMqttConfigRoute = "/rpc/MQTT.GetConfig";

	private const string SetMqttConfigRoute = "/rpc/MQTT.SetConfig";

	/// <inheritdoc />
	public async Task<MqttStatus> GetMqttStatusAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetMqttStatusRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.MqttStatus
			)
			?? throw new DeserializationException(GetMqttStatusRoute);
	}

	/// <inheritdoc />
	public async Task<MqttConfig> GetMqttConfigAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetMqttConfigRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.MqttConfig
			)
			?? throw new DeserializationException(GetMqttConfigRoute);
	}

	/// <inheritdoc />
	public async Task<SetConfigResult> SetMqttConfigAsync(
		MqttConfigUpdate config,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				SetMqttConfigRoute,
				new MqttSetConfigParameters
				{
					Config = config,
				},
				ShellyRpcJsonSerializerContext.Default.MqttSetConfigParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.SetConfigResult
			)
			?? throw new DeserializationException(SetMqttConfigRoute);
	}
}
