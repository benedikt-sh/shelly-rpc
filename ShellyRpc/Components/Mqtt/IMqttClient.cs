namespace ShellyRpc.Components.Mqtt;

public interface IMqttClient
{
	/// <summary>
	///		Implements the MQTT.GetStatus API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Mqtt#mqttgetstatus
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="MqttStatus"/> encoded MQTT status.</returns>
	Task<MqttStatus> GetMqttStatusAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the MQTT.GetConfig API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Mqtt#mqttgetconfig
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="MqttConfig"/> encoded MQTT config.</returns>
	Task<MqttConfig> GetMqttConfigAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the MQTT.SetConfig API of the Shelly-RPC-API.
	///
	///		Fields that are not set keep their value.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Mqtt#mqttsetconfig
	/// </summary>
	/// <param name="config">The configuration fields to change.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="SetConfigResult"/> encoded result of the configuration change.</returns>
	Task<SetConfigResult> SetMqttConfigAsync(
		MqttConfigUpdate config,
		CancellationToken cancellationToken = default
	);
}
