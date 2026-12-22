using System.Net;

namespace ShellyRpc.Tests;

internal sealed class StubDevice(string response = "null", TimeSpan? responseDelay = null)
	: HttpMessageHandler
{
	private static readonly TimeSpan _requestTimeout = TimeSpan.FromSeconds(1);

	public string? Request { get; private set; }

	public string? Body { get; private set; }

	public IShellyDevice Create(TimeSpan? requestTimeout = null)
	{
		var httpClient = new HttpClient(this)
		{
			BaseAddress = new Uri("http://192.168.1.10"),
			Timeout     = Timeout.InfiniteTimeSpan,
		};

		return new ShellyDevice(new RpcHttpClient(httpClient, requestTimeout ?? _requestTimeout));
	}

	protected override async Task<HttpResponseMessage> SendAsync(
		HttpRequestMessage request,
		CancellationToken cancellationToken
	)
	{
		Request = $"{request.Method} {request.RequestUri?.PathAndQuery}";
		Body    = request.Content == null ? null : await request.Content.ReadAsStringAsync(cancellationToken);

		await Task.Delay(responseDelay ?? TimeSpan.Zero, cancellationToken);

		return new HttpResponseMessage(HttpStatusCode.OK)
		{
			Content = new StringContent(response),
		};
	}
}
