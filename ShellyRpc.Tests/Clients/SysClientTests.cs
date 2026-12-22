using ShellyRpc.Components.Sys;

namespace ShellyRpc.Tests.Clients;

public class SysClientTests
{
	[Fact]
	public Task GetSysConfigAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Sys.GetSysConfigAsync(cancellationToken),
			"GET /rpc/Sys.GetConfig"
		);
	}

	[Fact]
	public Task SetSysConfigAsync_SendsOnlyFieldsThatAreSet()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Sys.SetSysConfigAsync(
					new SysConfigUpdate
					{
						Device = new SysConfigDeviceUpdate
						{
							Name = null,
						},
						Location = new SysConfigLocationUpdate
						{
							Timezone = "Europe/Berlin",
						},
					},
					cancellationToken
				),
			"POST /rpc/Sys.SetConfig",
			"""{"config":{"device":{"name":null},"location":{"tz":"Europe/Berlin"}}}"""
		);
	}

	[Fact]
	public Task SetTimeAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Sys.SetTimeAsync(1737104483.546, cancellationToken),
			"POST /rpc/Sys.SetTime",
			"""{"unixtime":1737104483.546}"""
		);
	}

	[Fact]
	public Task StartDiscoveryAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Sys.StartDiscoveryAsync(30, cancellationToken),
			"POST /rpc/Sys.StartDiscovery",
			"""{"duration":30}"""
		);
	}

	[Fact]
	public Task StopDiscoveryAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Sys.StopDiscoveryAsync(cancellationToken),
			"POST /rpc/Sys.StopDiscovery",
			"""{}"""
		);
	}

	[Fact]
	public Task CreateBackupAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Sys.CreateBackupAsync(true, cancellationToken),
			"POST /rpc/Sys.CreateBackup",
			"""{"encrypt":true}"""
		);
	}

	[Fact]
	public Task DownloadBackupAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Sys.DownloadBackupAsync(1024, 512, cancellationToken),
			"GET /rpc/Sys.DownloadBackup?offset=1024&len=512"
		);
	}

	[Fact]
	public Task UploadBackupAsync_SendsDataAsBase64()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Sys.UploadBackupAsync(0, [0xFB, 0xFF, 0xFE], false, cancellationToken),
			"POST /rpc/Sys.UploadBackup",
			"""{"offset":0,"data":"+//+","final":false}"""
		);
	}

	[Fact]
	public Task RestoreBackupAsync_OmitsKey_WhenItIsNotSpecified()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Sys.RestoreBackupAsync(cancellationToken: cancellationToken),
			"POST /rpc/Sys.RestoreBackup",
			"""{}"""
		);
	}

	[Fact]
	public Task RestoreBackupAsync_SendsKey_WhenItIsSpecified()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Sys.RestoreBackupAsync("key", cancellationToken),
			"POST /rpc/Sys.RestoreBackup",
			"""{"key":"key"}"""
		);
	}

	[Fact]
	public Task CreateDefaultConfigAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Sys.CreateDefaultConfigAsync("secret", cancellationToken),
			"POST /rpc/Sys.CreateDefaultConfig",
			"""{"password":"secret"}"""
		);
	}

	[Fact]
	public Task UploadDefaultConfigAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Sys.UploadDefaultConfigAsync("secret", 0, [0x00], true, cancellationToken),
			"POST /rpc/Sys.UploadDefaultConfig",
			"""{"password":"secret","offset":0,"data":"AA==","final":true}"""
		);
	}

	[Fact]
	public Task ApplyDefaultConfigAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Sys.ApplyDefaultConfigAsync("secret", "key", cancellationToken: cancellationToken),
			"POST /rpc/Sys.ApplyDefaultConfig",
			"""{"password":"secret","key":"key"}"""
		);
	}

	[Fact]
	public Task ClearDefaultConfigAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Sys.ClearDefaultConfigAsync("secret", cancellationToken),
			"POST /rpc/Sys.ClearDefaultConfig",
			"""{"password":"secret"}"""
		);
	}

	[Fact]
	public async Task CreateBackupAsync_ReturnsKey()
	{
		SysCreateBackupResult result = await new StubDevice(Fixture.Read(Fixture.Documentation, "Sys.CreateBackup"))
			.Create()
			.Sys
			.CreateBackupAsync(true, TestContext.Current.CancellationToken);

		Assert.Equal("a3b7k-m2xQp-L9t4n-d6Wfv-Zs1Ay", result.Key);
		Assert.True(result.RestartRequired);
	}

	[Fact]
	public async Task DownloadBackupAsync_ReturnsDecodedData()
	{
		SysDownloadBackupResult result = await new StubDevice(Fixture.Read(Fixture.Documentation, "Sys.DownloadBackup"))
			.Create()
			.Sys
			.DownloadBackupAsync(0, 4, TestContext.Current.CancellationToken);

		Assert.Equal("PK\u0003\u0004"u8.ToArray(), result.Data);
		Assert.Equal(1065, result.Left);
	}

	[Fact]
	public async Task UploadBackupAsync_ReturnsManifest_ForFinalChunk()
	{
		SysUploadResult? result = await new StubDevice(Fixture.Read(Fixture.Documentation, "Sys.UploadBackup"))
			.Create()
			.Sys
			.UploadBackupAsync(6144, [0x00], true, TestContext.Current.CancellationToken);

		Assert.Equal(1758267551, result?.Manifest?.CreatedAt);
		Assert.Equal("1.9.99", result?.Manifest?.FirmwareVersion);
		Assert.Equal("Pro4PM", result?.Manifest?.AppName);
		Assert.Equal("Living Room Lights", result?.Manifest?.DeviceName);
		Assert.True(result?.Manifest?.Encrypted);
	}
}
