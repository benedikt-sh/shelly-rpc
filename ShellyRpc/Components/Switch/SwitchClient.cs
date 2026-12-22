using System.Text.Json;

namespace ShellyRpc.Components.Switch;

internal sealed class SwitchClient(RpcHttpClient httpClient)
	: ISwitchClient
{
	private const string GetSwitchStatusRoute = "/rpc/Switch.GetStatus?id={0}";

	private const string GetSwitchConfigRoute = "/rpc/Switch.GetConfig?id={0}";

	private const string SetSwitchConfigRoute = "/rpc/Switch.SetConfig";

	private const string SetSwitchRoute = "/rpc/Switch.Set";

	private const string ToggleSwitchRoute = "/rpc/Switch.Toggle";

	private const string SetAllSwitchesRoute = "/rpc/Switch.SetAll";

	private const string ResetSwitchCountersRoute = "/rpc/Switch.ResetCounters";

	/// <inheritdoc />
	public async Task<SwitchStatus> GetSwitchStatusAsync(
		int switchComponentInstanceId = 0,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetSwitchStatusRoute.Replace(
					"{0}",
					switchComponentInstanceId.ToString()
				),
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.SwitchStatus
			)
			?? throw new DeserializationException(GetSwitchStatusRoute);
	}

	/// <inheritdoc />
	public async Task<SwitchConfig> GetSwitchConfigAsync(
		int switchComponentInstanceId = 0,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetSwitchConfigRoute.Replace(
					"{0}",
					switchComponentInstanceId.ToString()
				),
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.SwitchConfig
			)
			?? throw new DeserializationException(GetSwitchConfigRoute);
	}

	/// <inheritdoc />
	public async Task<SetConfigResult> SetSwitchConfigAsync(
		SwitchConfigUpdate config,
		int switchComponentInstanceId = 0,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				SetSwitchConfigRoute,
				new SwitchSetConfigParameters
				{
					Config = config,
					Id     = switchComponentInstanceId,
				},
				ShellyRpcJsonSerializerContext.Default.SwitchSetConfigParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.SetConfigResult
			)
			?? throw new DeserializationException(SetSwitchConfigRoute);
	}

	/// <inheritdoc />
	public async Task<SwitchSetResult> SetSwitchAsync(
		bool on,
		double? toggleAfter = null,
		string? tag = null,
		int switchComponentInstanceId = 0,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				SetSwitchRoute,
				new SwitchSetParameters
				{
					On          = on,
					ToggleAfter = toggleAfter,
					Tag         = tag,
					Id          = switchComponentInstanceId,
				},
				ShellyRpcJsonSerializerContext.Default.SwitchSetParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.SwitchSetResult
			)
			?? throw new DeserializationException(SetSwitchRoute);
	}

	/// <inheritdoc />
	public async Task<SwitchSetResult> ToggleSwitchAsync(
		string? tag = null,
		int switchComponentInstanceId = 0,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				ToggleSwitchRoute,
				new SwitchToggleParameters
				{
					Tag = tag,
					Id  = switchComponentInstanceId,
				},
				ShellyRpcJsonSerializerContext.Default.SwitchToggleParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.SwitchSetResult
			)
			?? throw new DeserializationException(ToggleSwitchRoute);
	}

	/// <inheritdoc />
	public async Task<SwitchSetAllResult?> SetAllSwitchesAsync(
		bool on,
		double? toggleAfter = null,
		string? tag = null,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				SetAllSwitchesRoute,
				new SwitchSetAllParameters
				{
					On          = on,
					ToggleAfter = toggleAfter,
					Tag         = tag,
				},
				ShellyRpcJsonSerializerContext.Default.SwitchSetAllParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
			await result.Content.ReadAsStringAsync(cancellationToken),
			ShellyRpcJsonSerializerContext.Default.SwitchSetAllResult
		);
	}

	/// <inheritdoc />
	public async Task<SwitchResetCountersResult> ResetSwitchCountersAsync(
		SwitchCounterType[]? types = null,
		int switchComponentInstanceId = 0,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				ResetSwitchCountersRoute,
				new SwitchResetCountersParameters
				{
					Types = types,
					Id    = switchComponentInstanceId,
				},
				ShellyRpcJsonSerializerContext.Default.SwitchResetCountersParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.SwitchResetCountersResult
			)
			?? throw new DeserializationException(ResetSwitchCountersRoute);
	}
}
