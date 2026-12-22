using ShellyRpc.Components.Shelly;

namespace ShellyRpc.Tests.Clients;

public class ShellyClientTests
{
	[Fact]
	public Task GetDeviceStatusAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Shelly.GetDeviceStatusAsync(cancellationToken),
			"GET /rpc/Shelly.GetStatus"
		);
	}

	[Fact]
	public Task GetDeviceConfigAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Shelly.GetDeviceConfigAsync(cancellationToken),
			"GET /rpc/Shelly.GetConfig"
		);
	}

	[Fact]
	public Task ListMethodsAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Shelly.ListMethodsAsync(cancellationToken),
			"GET /rpc/Shelly.ListMethods"
		);
	}

	[Fact]
	public Task ListTimezonesAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Shelly.ListTimezonesAsync(100, cancellationToken),
			"GET /rpc/Shelly.ListTimezones?offset=100"
		);
	}

	[Fact]
	public Task DetectLocationAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Shelly.DetectLocationAsync(cancellationToken: cancellationToken),
			"GET /rpc/Shelly.DetectLocation"
		);
	}

	[Fact]
	public Task CheckForUpdateAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Shelly.CheckForUpdateAsync(cancellationToken: cancellationToken),
			"GET /rpc/Shelly.CheckForUpdate"
		);
	}

	[Fact]
	public Task UpdateFirmwareAsync_SendsNoParameters_WhenNoneAreSpecified()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Shelly.UpdateFirmwareAsync(cancellationToken: cancellationToken),
			"POST /rpc/Shelly.Update",
			"""{}"""
		);
	}

	[Theory]
	[InlineData(FirmwareStage.Stable, "stable")]
	[InlineData(FirmwareStage.Beta, "beta")]
	public Task UpdateFirmwareAsync_SendsStage(FirmwareStage stage, string expected)
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Shelly.UpdateFirmwareAsync(stage, cancellationToken: cancellationToken),
			"POST /rpc/Shelly.Update",
			$$"""{"stage":"{{expected}}"}"""
		);
	}

	[Fact]
	public Task FactoryResetAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Shelly.FactoryResetAsync(cancellationToken),
			"POST /rpc/Shelly.FactoryReset",
			"""{}"""
		);
	}

	[Fact]
	public Task ResetWiFiConfigAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Shelly.ResetWiFiConfigAsync(cancellationToken),
			"POST /rpc/Shelly.ResetWiFiConfig",
			"""{}"""
		);
	}

	[Fact]
	public Task RebootAsync_OmitsDelay_WhenItIsNotSpecified()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Shelly.RebootAsync(cancellationToken: cancellationToken),
			"POST /rpc/Shelly.Reboot",
			"""{}"""
		);
	}

	[Fact]
	public Task RebootAsync_SendsDelay_WhenItIsSpecified()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Shelly.RebootAsync(2000, cancellationToken),
			"POST /rpc/Shelly.Reboot",
			"""{"delay_ms":2000}"""
		);
	}

	[Fact]
	public Task SetAuthAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Shelly.SetAuthAsync(
					"admin",
					"shellypro4pm-f008d1d8b8b8",
					"7f22c63135ab3c86d165d812fbab2ac30950ee53d86451e508c699e5de9c39ac",
					cancellationToken
				),
			"POST /rpc/Shelly.SetAuth",
			"""{"user":"admin","realm":"shellypro4pm-f008d1d8b8b8","ha1":"7f22c63135ab3c86d165d812fbab2ac30950ee53d86451e508c699e5de9c39ac"}"""
		);
	}

	[Fact]
	public Task SetAuthAsync_SendsNull_WhenAuthenticationIsDisabled()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Shelly.SetAuthAsync("admin", "shellypro4pm-f008d1d8b8b8", null, cancellationToken),
			"POST /rpc/Shelly.SetAuth",
			"""{"user":"admin","realm":"shellypro4pm-f008d1d8b8b8","ha1":null}"""
		);
	}

	[Fact]
	public Task PutUserCaAsync_SendsData()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Shelly.PutUserCaAsync("data", true, cancellationToken),
			"POST /rpc/Shelly.PutUserCA",
			"""{"data":"data","append":true}"""
		);
	}

	[Fact]
	public Task PutTlsClientCertAsync_SendsData()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Shelly.PutTlsClientCertAsync("data", true, cancellationToken),
			"POST /rpc/Shelly.PutTLSClientCert",
			"""{"data":"data","append":true}"""
		);
	}

	[Fact]
	public Task PutTlsClientKeyAsync_SendsData()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Shelly.PutTlsClientKeyAsync("data", true, cancellationToken),
			"POST /rpc/Shelly.PutTLSClientKey",
			"""{"data":"data","append":true}"""
		);
	}

	[Fact]
	public Task PutHttpServerCertAsync_SendsData()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Shelly.PutHttpServerCertAsync("data", true, cancellationToken),
			"POST /rpc/Shelly.PutHTTPServerCert",
			"""{"data":"data","append":true}"""
		);
	}

	[Fact]
	public Task PutHttpServerKeyAsync_SendsData()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Shelly.PutHttpServerKeyAsync("data", true, cancellationToken),
			"POST /rpc/Shelly.PutHTTPServerKey",
			"""{"data":"data","append":true}"""
		);
	}

	[Fact]
	public Task PutHttpServerCaBundleAsync_SendsData()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Shelly.PutHttpServerCaBundleAsync("data", true, cancellationToken),
			"POST /rpc/Shelly.PutHTTPServerCABundle",
			"""{"data":"data","append":true}"""
		);
	}

	[Fact]
	public Task PutUserCaAsync_SendsNull_WhenFileIsRemoved()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Shelly.PutUserCaAsync(null, cancellationToken: cancellationToken),
			"POST /rpc/Shelly.PutUserCA",
			"""{"data":null,"append":false}"""
		);
	}

	[Fact]
	public Task GetComponentsAsync_OmitsFilters_WhenTheyAreNotSpecified()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Shelly.GetComponentsAsync(cancellationToken: cancellationToken),
			"GET /rpc/Shelly.GetComponents?offset=0&dynamic_only=false"
		);
	}

	[Fact]
	public Task GetComponentsAsync_SendsFilters_WhenTheyAreSpecified()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Shelly.GetComponentsAsync(
					2,
					[DeviceComponentInclude.Status, DeviceComponentInclude.Config],
					["switch:0"],
					true,
					cancellationToken
				),
			"GET /rpc/Shelly.GetComponents?offset=2&include=%5B%22status%22%2C%22config%22%5D&keys=%5B%22switch%3A0%22%5D&dynamic_only=true"
		);
	}
}
