using System.Text.Json;

namespace ShellyRpc.Components.Cloud;

internal sealed class CloudClient(RpcHttpClient httpClient)
	: ICloudClient
{
	private const string GetCloudStatusRoute = "/rpc/Cloud.GetStatus";

	private const string GetCloudConfigRoute = "/rpc/Cloud.GetConfig";

	private const string SetCloudConfigRoute = "/rpc/Cloud.SetConfig";

	/// <inheritdoc />
	public async Task<CloudStatus> GetCloudStatusAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetCloudStatusRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.CloudStatus
			)
			?? throw new DeserializationException(GetCloudStatusRoute);
	}

	/// <inheritdoc />
	public async Task<CloudConfig> GetCloudConfigAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetCloudConfigRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.CloudConfig
			)
			?? throw new DeserializationException(GetCloudConfigRoute);
	}

	/// <inheritdoc />
	public async Task<SetConfigResult> SetCloudConfigAsync(
		CloudConfigUpdate config,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				SetCloudConfigRoute,
				new CloudSetConfigParameters
				{
					Config = config,
				},
				ShellyRpcJsonSerializerContext.Default.CloudSetConfigParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.SetConfigResult
			)
			?? throw new DeserializationException(SetCloudConfigRoute);
	}
}
