using ShellyRpc.Components.Mqtt;

namespace ShellyRpc.Tests.Clients;

public class MqttClientTests
{
	[Fact]
	public Task GetMqttStatusAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Mqtt.GetMqttStatusAsync(cancellationToken),
			"GET /rpc/MQTT.GetStatus"
		);
	}

	[Fact]
	public Task GetMqttConfigAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Mqtt.GetMqttConfigAsync(cancellationToken),
			"GET /rpc/MQTT.GetConfig"
		);
	}

	[Fact]
	public Task SetMqttConfigAsync_SendsOnlyFieldsThatAreSet()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Mqtt.SetMqttConfigAsync(
					new MqttConfigUpdate
					{
						Enabled  = true,
						Server   = "broker.hivemq.com:1883",
						ClientId = null,
					},
					cancellationToken
				),
			"POST /rpc/MQTT.SetConfig",
			"""{"config":{"enable":true,"server":"broker.hivemq.com:1883","client_id":null}}"""
		);
	}
}
