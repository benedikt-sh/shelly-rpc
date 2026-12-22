using ShellyRpc.Components.WiFi;

namespace ShellyRpc.Tests.Clients;

public class WiFiClientTests
{
	[Fact]
	public Task GetWiFiConfigAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.WiFi.GetWiFiConfigAsync(cancellationToken),
			"GET /rpc/WiFi.GetConfig"
		);
	}

	[Fact]
	public Task SetWiFiConfigAsync_SendsOnlyFieldsThatAreSet()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.WiFi.SetWiFiConfigAsync(
					new WiFiConfigUpdate
					{
						Station = new WiFiConfigStationUpdate
						{
							Ssid     = "test-wifi",
							Password = "secret",
							Enabled  = true,
						},
					},
					cancellationToken
				),
			"POST /rpc/WiFi.SetConfig",
			"""{"config":{"sta":{"ssid":"test-wifi","pass":"secret","enable":true}}}"""
		);
	}

	[Fact]
	public Task ScanAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.WiFi.ScanAsync(cancellationToken: cancellationToken),
			"GET /rpc/WiFi.Scan"
		);
	}

	[Fact]
	public Task ListAccessPointClientsAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.WiFi.ListAccessPointClientsAsync(cancellationToken),
			"GET /rpc/WiFi.ListAPClients"
		);
	}

	[Fact]
	public async Task ScanAsync_UsesRequestTimeout_WhenItIsLongerThanTheTimeoutOfTheDevice()
	{
		WiFiScanResult result = await new StubDevice(
				Fixture.Read(Fixture.Documentation, "WiFi.Scan"),
				TimeSpan.FromMilliseconds(200)
			)
			.Create(TimeSpan.FromMilliseconds(50))
			.WiFi
			.ScanAsync(TimeSpan.FromMinutes(1), TestContext.Current.CancellationToken);

		Assert.Equal(3, result.Results.Length);
	}
}
