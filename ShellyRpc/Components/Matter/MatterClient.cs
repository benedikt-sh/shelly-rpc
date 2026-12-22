using System.Text.Json;

namespace ShellyRpc.Components.Matter;

internal sealed class MatterClient(RpcHttpClient httpClient)
	: IMatterClient
{
	private const string GetMatterStatusRoute = "/rpc/Matter.GetStatus";

	private const string GetMatterConfigRoute = "/rpc/Matter.GetConfig";

	private const string SetMatterConfigRoute = "/rpc/Matter.SetConfig";

	private const string GetSetupCodeRoute = "/rpc/Matter.GetSetupCode";

	private const string FactoryResetRoute = "/rpc/Matter.FactoryReset";

	/// <inheritdoc />
	public async Task<MatterStatus> GetMatterStatusAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetMatterStatusRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.MatterStatus
			)
			?? throw new DeserializationException(GetMatterStatusRoute);
	}

	/// <inheritdoc />
	public async Task<MatterConfig> GetMatterConfigAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetMatterConfigRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.MatterConfig
			)
			?? throw new DeserializationException(GetMatterConfigRoute);
	}

	/// <inheritdoc />
	public async Task<SetConfigResult> SetMatterConfigAsync(
		MatterConfigUpdate config,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				SetMatterConfigRoute,
				new MatterSetConfigParameters
				{
					Config = config,
				},
				ShellyRpcJsonSerializerContext.Default.MatterSetConfigParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.SetConfigResult
			)
			?? throw new DeserializationException(SetMatterConfigRoute);
	}

	/// <inheritdoc />
	public async Task<MatterSetupCode> GetSetupCodeAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetSetupCodeRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.MatterSetupCode
			)
			?? throw new DeserializationException(GetSetupCodeRoute);
	}

	/// <inheritdoc />
	public async Task FactoryResetAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				FactoryResetRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();
	}
}
