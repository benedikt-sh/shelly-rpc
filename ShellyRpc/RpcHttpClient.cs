using System.Buffers;
using System.Net.Http.Headers;
using System.Text;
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

	public static string ToQueryValue<TValue>(TValue value, JsonTypeInfo<TValue> valueTypeInfo)
	{
		// Without the quotes of a JSON string, the device reads values like 1 or true as number or boolean.
		return Uri.EscapeDataString(Encoding.UTF8.GetString(Serialize(value, valueTypeInfo).Span));
	}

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
		return SendAsync(
			HttpMethod.Post,
			route,
			new ReadOnlyMemoryContent(Serialize(parameters, parametersTypeInfo)),
			timeout,
			cancellationToken
		);
	}

	private static ReadOnlyMemory<byte> Serialize<TValue>(TValue value, JsonTypeInfo<TValue> valueTypeInfo)
	{
		var buffer = new ArrayBufferWriter<byte>();

		using (var writer = new Utf8JsonWriter(buffer, _writerOptions))
		{
			JsonSerializer.Serialize(writer, value, valueTypeInfo);
		}

		return buffer.WrittenMemory;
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
