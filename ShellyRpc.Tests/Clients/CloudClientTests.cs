using ShellyRpc.Components.Cloud;

namespace ShellyRpc.Tests.Clients;

public class CloudClientTests
{
	[Fact]
	public Task GetCloudStatusAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Cloud.GetCloudStatusAsync(cancellationToken),
			"GET /rpc/Cloud.GetStatus"
		);
	}

	[Fact]
	public Task GetCloudConfigAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Cloud.GetCloudConfigAsync(cancellationToken),
			"GET /rpc/Cloud.GetConfig"
		);
	}

	[Fact]
	public Task SetCloudConfigAsync_SendsOnlyFieldsThatAreSet()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Cloud.SetCloudConfigAsync(
					new CloudConfigUpdate
					{
						Enabled = true,
					},
					cancellationToken
				),
			"POST /rpc/Cloud.SetConfig",
			"""{"config":{"enable":true}}"""
		);
	}
}
