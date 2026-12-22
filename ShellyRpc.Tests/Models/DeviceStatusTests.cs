using ShellyRpc.Components.Shelly;

namespace ShellyRpc.Tests.Models;

public class DeviceStatusTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		DeviceStatus status = Fixture.Deserialize(
			Fixture.Documentation,
			"Shelly.GetStatus",
			ShellyRpcJsonSerializerContext.Default.DeviceStatus
		);

		Assert.Equal("A8032ABE54DC", status.Sys.Mac);
		Assert.Equal("disconnected", status.WiFi.Status);
		Assert.False(status.Cloud.Connected);
		Assert.False(status.Mqtt.Connected);
		Assert.True(status.Ws.Connected);
		Assert.Equal(8.9, status.Switch0.Power);
		Assert.Null(status.PlugsUi);
		Assert.Null(status.Matter);

		Assert.Equal(["eth", "input:0", "input:1", "input:2", "input:3", "switch:1", "switch:2", "switch:3"], status.OtherComponents.Keys);
		Assert.Equal(1, status.OtherComponents["switch:1"].GetProperty("id").GetInt32());
	}
}
