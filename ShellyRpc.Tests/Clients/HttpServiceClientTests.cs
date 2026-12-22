using ShellyRpc.Components.Http;

namespace ShellyRpc.Tests.Clients;

public class HttpServiceClientTests
{
	[Fact]
	public Task GetAsync_OmitsOptionalParameters_WhenTheyAreNotSpecified()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Http.GetAsync("http://192.168.1.11", cancellationToken: cancellationToken),
			"POST /rpc/HTTP.GET",
			"""{"url":"http://192.168.1.11"}"""
		);
	}

	[Fact]
	public Task GetAsync_SendsOptionalParameters_WhenTheyAreSpecified()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Http.GetAsync(
					"https://192.168.1.11",
					5,
					"*",
					TimeSpan.FromSeconds(10),
					cancellationToken
				),
			"POST /rpc/HTTP.GET",
			"""{"url":"https://192.168.1.11","timeout":5,"ssl_ca":"*"}"""
		);
	}

	[Fact]
	public Task PostAsync_SendsText()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Http.PostAsync(
					"http://192.168.1.11",
					"text",
					contentType: "text/plain",
					cancellationToken: cancellationToken
				),
			"POST /rpc/HTTP.POST",
			"""{"url":"http://192.168.1.11","body":"text","content_type":"text/plain"}"""
		);
	}

	[Fact]
	public Task PostAsync_SendsBinaryDataAsBase64()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Http.PostAsync(
					"http://192.168.1.11",
					binaryBody: [0xFB, 0xFF, 0xFE],
					cancellationToken: cancellationToken
				),
			"POST /rpc/HTTP.POST",
			"""{"url":"http://192.168.1.11","body_b64":"+//+"}"""
		);
	}

	[Fact]
	public Task RequestAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Http.RequestAsync(
					HttpRequestMethod.Put,
					"http://192.168.1.11",
					"{}",
					headers: new Dictionary<string, string>
					{
						["X-Test"] = "1",
					},
					cancellationToken: cancellationToken
				),
			"POST /rpc/HTTP.Request",
			"""{"method":"PUT","url":"http://192.168.1.11","body":"{}","headers":{"X-Test":"1"}}"""
		);
	}

	[Theory]
	[InlineData(HttpRequestMethod.Get, "GET")]
	[InlineData(HttpRequestMethod.Post, "POST")]
	[InlineData(HttpRequestMethod.Put, "PUT")]
	[InlineData(HttpRequestMethod.Head, "HEAD")]
	[InlineData(HttpRequestMethod.Delete, "DELETE")]
	public Task RequestAsync_SendsMethod(HttpRequestMethod method, string expected)
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Http.RequestAsync(method, "http://192.168.1.11", cancellationToken: cancellationToken),
			"POST /rpc/HTTP.Request",
			$$"""{"method":"{{expected}}","url":"http://192.168.1.11"}"""
		);
	}
}
