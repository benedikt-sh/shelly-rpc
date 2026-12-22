using ShellyRpc.Components.WiFi;

namespace ShellyRpc.Tests.Models;

public class WiFiScanResultTests
{
	[Fact]
	public void Deserialize_ReadsNetworks()
	{
		WiFiScanResult result = Fixture.Deserialize(
			Fixture.Documentation,
			"WiFi.Scan",
			ShellyRpcJsonSerializerContext.Default.WiFiScanResult
		);

		Assert.Equal(3, result.Results.Length);
		Assert.Equal("Shelly", result.Results[1].Ssid);
		Assert.Equal("26:18:d6:82:2b:80", result.Results[1].Bssid);
		Assert.Equal(3, result.Results[1].Authentication);
		Assert.Equal(11, result.Results[1].Channel);
		Assert.Equal(-87, result.Results[1].Rssi);
	}
}
