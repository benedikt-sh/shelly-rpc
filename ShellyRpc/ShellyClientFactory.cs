using System.Net;

namespace ShellyRpc;

/// <summary>
///		Creates <see cref="IShellyDevice"/> instances for Shelly Gen2+ devices.
/// </summary>
public sealed class ShellyClientFactory
	: IShellyClientFactory,
		IDisposable
{
	internal const string HttpClientName = "ShellyRpc";

	private const string DefaultUsername = "admin";

	private static readonly TimeSpan _defaultRequestTimeout = TimeSpan.FromSeconds(1);

	private readonly ShellyCredentialStore _credentialStore;

	private readonly Func<HttpClient> _createHttpClient;

	private readonly SocketsHttpHandler? _ownedHandler;

	/// <summary>
	///		Creates a factory that manages its own HTTP handler, for use without dependency injection.
	///		With dependency injection, register the factory with <c>AddShellyRpc</c> instead.
	/// </summary>
	public ShellyClientFactory()
	{
		var handler = new SocketsHttpHandler
		{
			Credentials              = new ShellyCredentialStore(),
			PooledConnectionLifetime = TimeSpan.FromMinutes(15)
		};

		_credentialStore  = (ShellyCredentialStore)handler.Credentials;
		_ownedHandler     = handler;
		_createHttpClient = () => new HttpClient(handler, disposeHandler: false);
	}

	internal ShellyClientFactory(IHttpClientFactory httpClientFactory, ShellyCredentialStore credentialStore)
	{
		_credentialStore  = credentialStore;
		_createHttpClient = () => httpClientFactory.CreateClient(HttpClientName);
	}

	/// <inheritdoc />
	public IShellyDevice Create(ShellyDeviceConfiguration deviceConfiguration)
	{
		var baseAddress = new Uri(deviceConfiguration.BaseUrl);

		TimeSpan requestTimeout = deviceConfiguration.RequestTimeout ?? _defaultRequestTimeout;

		// InfiniteTimeSpan is -1 ms, so the check would reject it.
		if (requestTimeout != Timeout.InfiniteTimeSpan)
		{
			ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(requestTimeout, TimeSpan.Zero);
		}

		if (deviceConfiguration.Password != null)
		{
			_credentialStore.Set(
				baseAddress,
				new NetworkCredential(deviceConfiguration.Username ?? DefaultUsername, deviceConfiguration.Password)
			);
		}

		HttpClient httpClient = _createHttpClient();
		httpClient.BaseAddress = baseAddress;

		// RpcHttpClient applies the timeout per request, longer ones would be cut off by the default of 100 seconds.
		httpClient.Timeout = Timeout.InfiniteTimeSpan;

		return new ShellyDevice(new RpcHttpClient(httpClient, requestTimeout));
	}

	/// <summary>
	///		Disposes the HTTP handler of a factory created with the parameterless constructor.
	///		Does nothing for a factory registered with <c>AddShellyRpc</c>, whose handlers are managed
	///		by the <see cref="IHttpClientFactory"/>.
	/// </summary>
	public void Dispose()
	{
		_ownedHandler?.Dispose();
	}
}
