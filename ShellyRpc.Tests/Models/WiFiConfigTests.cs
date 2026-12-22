using ShellyRpc.Components.WiFi;

namespace ShellyRpc.Tests.Models;

public class WiFiConfigTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		WiFiConfig config = Fixture.Deserialize(
			Fixture.Documentation,
			"WiFi.GetConfig",
			ShellyRpcJsonSerializerContext.Default.WiFiConfig
		);

		Assert.Equal("ShellyPlus2PM-A8032AB636EC", config.AccessPoint.Ssid);
		Assert.True(config.AccessPoint.IsOpen);
		Assert.True(config.AccessPoint.Enabled);
		Assert.False(config.AccessPoint.RangeExtender?.Enabled);
		Assert.Equal("Allterco WiFi", config.Station.Ssid);
		Assert.True(config.Station.Enabled);
		Assert.Equal("dhcp", config.Station.Ipv4Mode);
		Assert.Null(config.Station.Ip);
		Assert.Null(config.FallbackStation.Ssid);
		Assert.False(config.FallbackStation.Enabled);
		Assert.Equal(-80, config.Roaming.RssiThreshold);
		Assert.Equal(60, config.Roaming.Interval);
	}
}
