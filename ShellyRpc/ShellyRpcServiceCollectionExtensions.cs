using Microsoft.Extensions.DependencyInjection;

namespace ShellyRpc;

/// <summary>
///		Extension methods to register ShellyRpc in an <see cref="IServiceCollection"/>.
/// </summary>
public static class ShellyRpcServiceCollectionExtensions
{
	/// <summary>
	///		Adds the <see cref="IShellyClientFactory"/> and the named HTTP client it uses.
	/// </summary>
	/// <param name="services">The service collection to add the services to.</param>
	/// <returns>
	///		The <see cref="IHttpClientBuilder"/> of the Shelly HTTP client, e.g. to add resilience or logging.
	/// </returns>
	public static IHttpClientBuilder AddShellyRpc(this IServiceCollection services)
	{
		services.AddSingleton<ShellyCredentialStore>();
		services.AddSingleton<IShellyClientFactory>(serviceProvider => new ShellyClientFactory(
				serviceProvider.GetRequiredService<IHttpClientFactory>(),
				serviceProvider.GetRequiredService<ShellyCredentialStore>()
			)
		);

		return services
			.AddHttpClient(ShellyClientFactory.HttpClientName)
			.ConfigurePrimaryHttpMessageHandler(serviceProvider => new SocketsHttpHandler
				{
					Credentials = serviceProvider.GetRequiredService<ShellyCredentialStore>(),
				}
			);
	}
}
