using ShellyRpc.Components.Matter;

namespace ShellyRpc.Tests.Clients;

public class MatterClientTests
{
	[Fact]
	public Task GetMatterStatusAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Matter.GetMatterStatusAsync(cancellationToken),
			"GET /rpc/Matter.GetStatus"
		);
	}

	[Fact]
	public Task GetMatterConfigAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Matter.GetMatterConfigAsync(cancellationToken),
			"GET /rpc/Matter.GetConfig"
		);
	}

	[Fact]
	public Task SetMatterConfigAsync_SendsOnlyFieldsThatAreSet()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Matter.SetMatterConfigAsync(
					new MatterConfigUpdate
					{
						Enabled = false,
					},
					cancellationToken
				),
			"POST /rpc/Matter.SetConfig",
			"""{"config":{"enable":false}}"""
		);
	}

	[Fact]
	public Task GetSetupCodeAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Matter.GetSetupCodeAsync(cancellationToken),
			"GET /rpc/Matter.GetSetupCode"
		);
	}

	[Fact]
	public Task FactoryResetAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Matter.FactoryResetAsync(cancellationToken),
			"POST /rpc/Matter.FactoryReset",
			"""{}"""
		);
	}
}
