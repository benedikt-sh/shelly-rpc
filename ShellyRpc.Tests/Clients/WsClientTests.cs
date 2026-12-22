using ShellyRpc.Components.Ws;

namespace ShellyRpc.Tests.Clients;

public class WsClientTests
{
	[Fact]
	public Task GetWsStatusAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Ws.GetWsStatusAsync(cancellationToken),
			"GET /rpc/Ws.GetStatus"
		);
	}

	[Fact]
	public Task GetWsConfigAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Ws.GetWsConfigAsync(cancellationToken),
			"GET /rpc/Ws.GetConfig"
		);
	}

	[Fact]
	public Task SetWsConfigAsync_SendsOnlyFieldsThatAreSet()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Ws.SetWsConfigAsync(
					new WsConfigUpdate
					{
						SslCa = "*",
					},
					cancellationToken
				),
			"POST /rpc/Ws.SetConfig",
			"""{"config":{"ssl_ca":"*"}}"""
		);
	}
}
