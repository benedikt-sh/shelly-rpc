using ShellyRpc.Components.Mqtt;

namespace ShellyRpc.Tests.Models;

public class MqttConfigTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		MqttConfig config = Fixture.Deserialize(
			Fixture.Documentation,
			"MQTT.GetConfig",
			ShellyRpcJsonSerializerContext.Default.MqttConfig
		);

		Assert.False(config.Enabled);
		Assert.Null(config.Server);
		Assert.Null(config.ClientId);
		Assert.Null(config.SslCa);
		Assert.Equal("shellypro1-84cca87c1f90", config.TopicPrefix);
		Assert.True(config.RpcNotifications);
		Assert.False(config.StatusNotifications);
		Assert.False(config.UseClientCertificate);
		Assert.True(config.RpcEnabled);
		Assert.True(config.ControlEnabled);
	}
}
