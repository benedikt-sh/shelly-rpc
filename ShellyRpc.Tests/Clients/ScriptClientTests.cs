using ShellyRpc.Components.Script;

namespace ShellyRpc.Tests.Clients;

public class ScriptClientTests
{
	[Fact]
	public Task GetScriptStatusAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Script.GetScriptStatusAsync(1, cancellationToken),
			"GET /rpc/Script.GetStatus?id=1"
		);
	}

	[Fact]
	public Task GetScriptConfigAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Script.GetScriptConfigAsync(1, cancellationToken),
			"GET /rpc/Script.GetConfig?id=1"
		);
	}

	[Fact]
	public Task SetScriptConfigAsync_SendsOnlyFieldsThatAreSet()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Script.SetScriptConfigAsync(
					1,
					new ScriptConfigUpdate
					{
						Enabled = true,
					},
					cancellationToken
				),
			"POST /rpc/Script.SetConfig",
			"""{"id":1,"config":{"enable":true}}"""
		);
	}

	[Fact]
	public Task ListScriptsAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Script.ListScriptsAsync(cancellationToken),
			"GET /rpc/Script.List"
		);
	}

	[Fact]
	public Task CreateScriptAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Script.CreateScriptAsync("my_script", cancellationToken),
			"POST /rpc/Script.Create",
			"""{"name":"my_script"}"""
		);
	}

	[Fact]
	public Task DeleteScriptAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Script.DeleteScriptAsync(1, cancellationToken),
			"POST /rpc/Script.Delete",
			"""{"id":1}"""
		);
	}

	[Fact]
	public Task StartScriptAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Script.StartScriptAsync(1, cancellationToken),
			"POST /rpc/Script.Start",
			"""{"id":1}"""
		);
	}

	[Fact]
	public Task StopScriptAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Script.StopScriptAsync(1, cancellationToken),
			"POST /rpc/Script.Stop",
			"""{"id":1}"""
		);
	}

	[Fact]
	public Task PutCodeAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Script.PutCodeAsync(1, "print('ü' + 5 > 6)", true, cancellationToken),
			"POST /rpc/Script.PutCode",
			"""{"id":1,"code":"print('ü' + 5 > 6)","append":true}"""
		);
	}

	[Fact]
	public Task GetCodeAsync_OmitsLength_WhenItIsNotSpecified()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Script.GetCodeAsync(1, cancellationToken: cancellationToken),
			"GET /rpc/Script.GetCode?id=1&offset=0"
		);
	}

	[Fact]
	public Task GetCodeAsync_SendsLength_WhenItIsSpecified()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Script.GetCodeAsync(1, 1024, 512, cancellationToken),
			"GET /rpc/Script.GetCode?id=1&offset=1024&len=512"
		);
	}

	[Fact]
	public Task EvalAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Script.EvalAsync(1, "a+5", cancellationToken),
			"POST /rpc/Script.Eval",
			"""{"id":1,"code":"a+5"}"""
		);
	}
}
