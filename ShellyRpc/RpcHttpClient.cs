using System.Buffers;
using System.Net.Http.Headers;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace ShellyRpc;

internal sealed class RpcHttpClient(HttpClient httpClient, TimeSpan requestTimeout)
{
	private const string JsonMediaType = "application/json";

	// Sends text as UTF-8 instead of \uXXXX, so it does not depend on how the firmware decodes escape sequences.
	private static readonly JsonWriterOptions _writerOptions = new JsonWriterOptions
	{
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
	};

	public Task<HttpResponseMessage> GetAsync(string route, CancellationToken cancellationToken)
	{
		return GetAsync(route, null, cancellationToken);
	}

	public Task<HttpResponseMessage> GetAsync(string route, TimeSpan? timeout, CancellationToken cancellationToken)
	{
		return SendAsync(HttpMethod.Get, route, null, timeout, cancellationToken);
	}

	public Task<HttpResponseMessage> PostAsync(string route, CancellationToken cancellationToken)
	{
		return SendAsync(HttpMethod.Post, route, new ReadOnlyMemoryContent("{}"u8.ToArray()), null, cancellationToken);
	}

	public Task<HttpResponseMessage> PostAsync<TParameters>(
		string route,
		TParameters parameters,
		JsonTypeInfo<TParameters> parametersTypeInfo,
		CancellationToken cancellationToken
	)
	{
		return PostAsync(route, parameters, parametersTypeInfo, null, cancellationToken);
	}

	public Task<HttpResponseMessage> PostAsync<TParameters>(
		string route,
		TParameters parameters,
		JsonTypeInfo<TParameters> parametersTypeInfo,
		TimeSpan? timeout,
		CancellationToken cancellationToken
	)
	{
		var body = new ArrayBufferWriter<byte>();

		using (var writer = new Utf8JsonWriter(body, _writerOptions))
		{
			JsonSerializer.Serialize(writer, parameters, parametersTypeInfo);
		}

		return SendAsync(
			HttpMethod.Post,
			route,
			new ReadOnlyMemoryContent(body.WrittenMemory),
			timeout,
			cancellationToken
		);
	}

	private async Task<HttpResponseMessage> SendAsync(
		HttpMethod method,
		string route,
		HttpContent? content,
		TimeSpan? timeout,
		CancellationToken cancellationToken
	)
	{
		TimeSpan effectiveTimeout = timeout ?? requestTimeout;

		using var timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		timeoutSource.CancelAfter(effectiveTimeout);

		using var request = new HttpRequestMessage(method, route);

		if (content != null)
		{
			content.Headers.ContentType = new MediaTypeHeaderValue(JsonMediaType);
			request.Content             = content;
		}

		try
		{
			return await httpClient.SendAsync(request, timeoutSource.Token);
		}
		catch (OperationCanceledException exception)
			when (timeoutSource.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
		{
			// Same exceptions as for HttpClient.Timeout, which cannot be changed per request.
			var timeoutException = new TimeoutException(
				$"The request exceeded the timeout of {effectiveTimeout.TotalSeconds} seconds.",
				exception
			);

			throw new TaskCanceledException(timeoutException.Message, timeoutException);
		}
	}
}
