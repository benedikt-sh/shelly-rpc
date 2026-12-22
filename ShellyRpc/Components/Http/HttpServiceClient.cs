using System.Text.Json;

namespace ShellyRpc.Components.Http;

internal sealed class HttpServiceClient(RpcHttpClient httpClient)
	: IHttpServiceClient
{
	private const string GetRoute = "/rpc/HTTP.GET";

	private const string PostRoute = "/rpc/HTTP.POST";

	private const string RequestRoute = "/rpc/HTTP.Request";

	/// <inheritdoc />
	public async Task<HttpResult> GetAsync(
		string url,
		int? timeout = null,
		string? sslCa = null,
		TimeSpan? requestTimeout = null,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				GetRoute,
				new HttpGetParameters
				{
					Url     = url,
					Timeout = timeout,
					SslCa   = sslCa,
				},
				ShellyRpcJsonSerializerContext.Default.HttpGetParameters,
				requestTimeout,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.HttpResult
			)
			?? throw new DeserializationException(GetRoute);
	}

	/// <inheritdoc />
	public async Task<HttpResult> PostAsync(
		string url,
		string? body = null,
		byte[]? binaryBody = null,
		string? contentType = null,
		int? timeout = null,
		string? sslCa = null,
		TimeSpan? requestTimeout = null,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				PostRoute,
				new HttpPostParameters
				{
					Url         = url,
					Body        = body,
					BinaryBody  = binaryBody,
					ContentType = contentType,
					Timeout     = timeout,
					SslCa       = sslCa,
				},
				ShellyRpcJsonSerializerContext.Default.HttpPostParameters,
				requestTimeout,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.HttpResult
			)
			?? throw new DeserializationException(PostRoute);
	}

	/// <inheritdoc />
	public async Task<HttpResult> RequestAsync(
		HttpRequestMethod method,
		string url,
		string? body = null,
		byte[]? binaryBody = null,
		Dictionary<string, string>? headers = null,
		int? timeout = null,
		string? sslCa = null,
		TimeSpan? requestTimeout = null,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				RequestRoute,
				new HttpRequestParameters
				{
					Method     = method,
					Url        = url,
					Body       = body,
					BinaryBody = binaryBody,
					Headers    = headers,
					Timeout    = timeout,
					SslCa      = sslCa,
				},
				ShellyRpcJsonSerializerContext.Default.HttpRequestParameters,
				requestTimeout,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.HttpResult
			)
			?? throw new DeserializationException(RequestRoute);
	}
}
