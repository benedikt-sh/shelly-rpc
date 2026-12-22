using ShellyRpc.Components.Mqtt;

namespace ShellyRpc.Tests.Models;

public class MqttStatusTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		MqttStatus status = Fixture.Deserialize(
			Fixture.Documentation,
			"MQTT.GetStatus",
			ShellyRpcJsonSerializerContext.Default.MqttStatus
		);

		Assert.False(status.Connected);
	}
}
