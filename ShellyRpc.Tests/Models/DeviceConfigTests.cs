using ShellyRpc.Components.Shelly;

namespace ShellyRpc.Tests.Models;

public class DeviceConfigTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		DeviceConfig config = Fixture.Deserialize(
			Fixture.Documentation,
			"Shelly.GetConfig",
			ShellyRpcJsonSerializerContext.Default.DeviceConfig
		);

		Assert.Equal("Europe/Sofia", config.Sys.Location.Timezone);
		Assert.Equal("ShellyPro4PM-F008D1D8B8B8", config.WiFi.AccessPoint.Ssid);
		Assert.False(config.Cloud.Enabled);
		Assert.False(config.Mqtt.Enabled);
		Assert.False(config.Ws.Enabled);
		Assert.Equal(60, config.Switch0.AutoOnDelay);
		Assert.Null(config.PlugsUi);
		Assert.Null(config.Matter);
		Assert.Equal("dhcp", config.OtherComponents["eth"].GetProperty("ipv4mode").GetString());
	}
}
