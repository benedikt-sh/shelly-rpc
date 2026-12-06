using ShellyRpc.Components.WiFi;

namespace ShellyRpc.Tests.Models;

public class WiFiStatusTests
{
	[Theory]
	[InlineData(Fixture.PlusPlugS, "192.0.2.10", -63)]
	[InlineData(Fixture.PlugSG3, "192.0.2.11", -54)]
	public void Deserialize_ReadsConnection(string device, string stationIp, double rssi)
	{
		WiFiStatus status = Load(device);

		Assert.Equal("got ip", status.Status);
		Assert.Equal(stationIp, status.StationIp);
		Assert.Equal("test-wifi", status.Ssid);
		Assert.Equal(rssi, status.Rssi);
	}

	[Fact]
	public void Deserialize_ChannelIsNull_WhenDeviceDoesNotReportIt()
	{
		Assert.Null(Load(Fixture.PlusPlugS).Channel);
		Assert.Equal(6, Load(Fixture.PlugSG3).Channel);
	}

	private static WiFiStatus Load(string device)
	{
		return Fixture.Deserialize(device, "WiFi.GetStatus", ShellyRpcJsonSerializerContext.Default.WiFiStatus);
	}
}
