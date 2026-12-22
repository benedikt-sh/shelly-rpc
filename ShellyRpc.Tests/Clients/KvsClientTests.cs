using ShellyRpc.Components.Kvs;

namespace ShellyRpc.Tests.Clients;

public class KvsClientTests
{
	[Fact]
	public Task GetKvsItemAsync_QuotesKey()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Kvs.GetKvsItemAsync("1&ü", cancellationToken),
			"GET /rpc/KVS.Get?key=%221%26%C3%BC%22"
		);
	}

	[Fact]
	public Task GetManyKvsItemsAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Kvs.GetManyKvsItemsAsync("item*", 10, cancellationToken),
			"GET /rpc/KVS.GetMany?match=%22item%2A%22&offset=10"
		);
	}

	[Fact]
	public Task ListKvsKeysAsync_MatchesAllKeys_WhenPatternIsNotSpecified()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Kvs.ListKvsKeysAsync(cancellationToken: cancellationToken),
			"GET /rpc/KVS.List?match=%22%2A%22"
		);
	}

	[Fact]
	public Task SetKvsItemAsync_SendsString()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Kvs.SetKvsItemAsync("item1", "value1", cancellationToken: cancellationToken),
			"POST /rpc/KVS.Set",
			"""{"key":"item1","value":"value1"}"""
		);
	}

	[Fact]
	public Task SetKvsItemAsync_SendsNumberAndEtag()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Kvs.SetKvsItemAsync("item1", 1.5, "etag", cancellationToken),
			"POST /rpc/KVS.Set",
			"""{"key":"item1","value":1.5,"etag":"etag"}"""
		);
	}

	[Fact]
	public Task SetKvsItemAsync_SendsNull()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Kvs.SetKvsItemAsync("item1", null, cancellationToken: cancellationToken),
			"POST /rpc/KVS.Set",
			"""{"key":"item1","value":null}"""
		);
	}

	[Fact]
	public Task DeleteKvsItemAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Kvs.DeleteKvsItemAsync("item1", cancellationToken: cancellationToken),
			"POST /rpc/KVS.Delete",
			"""{"key":"item1"}"""
		);
	}
}
