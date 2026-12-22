using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace ShellyRpc.Components.Shelly;

internal sealed class ShellyClient(RpcHttpClient httpClient)
	: IShellyClient
{
	private const string GetDeviceInfoRoute = "/rpc/Shelly.GetDeviceInfo?ident={0}";

	private const string GetDeviceStatusRoute = "/rpc/Shelly.GetStatus";

	private const string GetDeviceConfigRoute = "/rpc/Shelly.GetConfig";

	private const string ListMethodsRoute = "/rpc/Shelly.ListMethods";

	private const string ListTimezonesRoute = "/rpc/Shelly.ListTimezones?offset={0}";

	private const string DetectLocationRoute = "/rpc/Shelly.DetectLocation";

	private const string CheckForUpdateRoute = "/rpc/Shelly.CheckForUpdate";

	private const string UpdateFirmwareRoute = "/rpc/Shelly.Update";

	private const string FactoryResetRoute = "/rpc/Shelly.FactoryReset";

	private const string ResetWiFiConfigRoute = "/rpc/Shelly.ResetWiFiConfig";

	private const string RebootRoute = "/rpc/Shelly.Reboot";

	private const string SetAuthRoute = "/rpc/Shelly.SetAuth";

	private const string PutUserCaRoute = "/rpc/Shelly.PutUserCA";

	private const string PutTlsClientCertRoute = "/rpc/Shelly.PutTLSClientCert";

	private const string PutTlsClientKeyRoute = "/rpc/Shelly.PutTLSClientKey";

	private const string PutHttpServerCertRoute = "/rpc/Shelly.PutHTTPServerCert";

	private const string PutHttpServerKeyRoute = "/rpc/Shelly.PutHTTPServerKey";

	private const string PutHttpServerCaBundleRoute = "/rpc/Shelly.PutHTTPServerCABundle";

	private const string GetComponentsRoute = "/rpc/Shelly.GetComponents?offset={0}{1}{2}&dynamic_only={3}";

	/// <inheritdoc />
	public async Task<DeviceInfo> GetDeviceInfoAsync(
		bool includeExtraIdentifyingInformation = false,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetDeviceInfoRoute.Replace(
					"{0}",
					includeExtraIdentifyingInformation ? "true" : "false"
				),
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.DeviceInfo
			)
			?? throw new DeserializationException(GetDeviceInfoRoute);
	}

	/// <inheritdoc />
	public async Task<DeviceStatus> GetDeviceStatusAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetDeviceStatusRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.DeviceStatus
			)
			?? throw new DeserializationException(GetDeviceStatusRoute);
	}

	/// <inheritdoc />
	public async Task<DeviceConfig> GetDeviceConfigAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetDeviceConfigRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.DeviceConfig
			)
			?? throw new DeserializationException(GetDeviceConfigRoute);
	}

	/// <inheritdoc />
	public async Task<DeviceMethods> ListMethodsAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				ListMethodsRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.DeviceMethods
			)
			?? throw new DeserializationException(ListMethodsRoute);
	}

	/// <inheritdoc />
	public async Task<DeviceTimezones> ListTimezonesAsync(
		int offset = 0,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				ListTimezonesRoute.Replace(
					"{0}",
					offset.ToString()
				),
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.DeviceTimezones
			)
			?? throw new DeserializationException(ListTimezonesRoute);
	}

	/// <inheritdoc />
	public async Task<DeviceLocation> DetectLocationAsync(
		TimeSpan? requestTimeout = null,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				DetectLocationRoute,
				requestTimeout,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.DeviceLocation
			)
			?? throw new DeserializationException(DetectLocationRoute);
	}

	/// <inheritdoc />
	public async Task<DeviceFirmwareUpdates> CheckForUpdateAsync(
		TimeSpan? requestTimeout = null,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				CheckForUpdateRoute,
				requestTimeout,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.DeviceFirmwareUpdates
			)
			?? throw new DeserializationException(CheckForUpdateRoute);
	}

	/// <inheritdoc />
	public async Task UpdateFirmwareAsync(
		FirmwareStage? stage = null,
		string? url = null,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				UpdateFirmwareRoute,
				new ShellyUpdateParameters
				{
					Stage = stage,
					Url   = url,
				},
				ShellyRpcJsonSerializerContext.Default.ShellyUpdateParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();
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

	/// <inheritdoc />
	public async Task ResetWiFiConfigAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				ResetWiFiConfigRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();
	}

	/// <inheritdoc />
	public async Task RebootAsync(
		int? delay = null,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				RebootRoute,
				new ShellyRebootParameters
				{
					Delay = delay,
				},
				ShellyRpcJsonSerializerContext.Default.ShellyRebootParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();
	}

	/// <inheritdoc />
	public async Task SetAuthAsync(
		string user,
		string realm,
		string? ha1,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				SetAuthRoute,
				new ShellySetAuthParameters
				{
					User  = user,
					Realm = realm,
					Ha1   = ha1,
				},
				ShellyRpcJsonSerializerContext.Default.ShellySetAuthParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();
	}

	/// <inheritdoc />
	public async Task<DevicePutFileResult> PutUserCaAsync(
		string? data,
		bool append = false,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				PutUserCaRoute,
				new ShellyPutFileParameters
				{
					Data   = data,
					Append = append,
				},
				ShellyRpcJsonSerializerContext.Default.ShellyPutFileParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.DevicePutFileResult
			)
			?? throw new DeserializationException(PutUserCaRoute);
	}

	/// <inheritdoc />
	public async Task<DevicePutFileResult> PutTlsClientCertAsync(
		string? data,
		bool append = false,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				PutTlsClientCertRoute,
				new ShellyPutFileParameters
				{
					Data   = data,
					Append = append,
				},
				ShellyRpcJsonSerializerContext.Default.ShellyPutFileParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.DevicePutFileResult
			)
			?? throw new DeserializationException(PutTlsClientCertRoute);
	}

	/// <inheritdoc />
	public async Task<DevicePutFileResult> PutTlsClientKeyAsync(
		string? data,
		bool append = false,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				PutTlsClientKeyRoute,
				new ShellyPutFileParameters
				{
					Data   = data,
					Append = append,
				},
				ShellyRpcJsonSerializerContext.Default.ShellyPutFileParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.DevicePutFileResult
			)
			?? throw new DeserializationException(PutTlsClientKeyRoute);
	}

	/// <inheritdoc />
	public async Task<DevicePutServerFileResult> PutHttpServerCertAsync(
		string? data,
		bool append = false,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				PutHttpServerCertRoute,
				new ShellyPutFileParameters
				{
					Data   = data,
					Append = append,
				},
				ShellyRpcJsonSerializerContext.Default.ShellyPutFileParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.DevicePutServerFileResult
			)
			?? throw new DeserializationException(PutHttpServerCertRoute);
	}

	/// <inheritdoc />
	public async Task<DevicePutServerFileResult> PutHttpServerKeyAsync(
		string? data,
		bool append = false,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				PutHttpServerKeyRoute,
				new ShellyPutFileParameters
				{
					Data   = data,
					Append = append,
				},
				ShellyRpcJsonSerializerContext.Default.ShellyPutFileParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.DevicePutServerFileResult
			)
			?? throw new DeserializationException(PutHttpServerKeyRoute);
	}

	/// <inheritdoc />
	public async Task<DevicePutServerFileResult> PutHttpServerCaBundleAsync(
		string? data,
		bool append = false,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				PutHttpServerCaBundleRoute,
				new ShellyPutFileParameters
				{
					Data   = data,
					Append = append,
				},
				ShellyRpcJsonSerializerContext.Default.ShellyPutFileParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.DevicePutServerFileResult
			)
			?? throw new DeserializationException(PutHttpServerCaBundleRoute);
	}

	/// <inheritdoc />
	public async Task<DeviceComponents> GetComponentsAsync(
		int offset = 0,
		DeviceComponentInclude[]? include = null,
		string[]? keys = null,
		bool dynamicOnly = false,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetComponentsRoute
					.Replace("{0}", offset.ToString())
					.Replace(
						"{1}",
						ToQueryParameter(
							"include",
							include,
							ShellyRpcJsonSerializerContext.Default.DeviceComponentIncludeArray
						)
					)
					.Replace(
						"{2}",
						ToQueryParameter("keys", keys, ShellyRpcJsonSerializerContext.Default.StringArray)
					)
					.Replace("{3}", dynamicOnly ? "true" : "false"),
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.DeviceComponents
			)
			?? throw new DeserializationException(GetComponentsRoute);
	}

	private static string ToQueryParameter<TValue>(
		string name,
		TValue[]? values,
		JsonTypeInfo<TValue[]> valuesTypeInfo
	)
	{
		return values == null
			? string.Empty
			: $"&{name}={RpcHttpClient.ToQueryValue(values, valuesTypeInfo)}";
	}
}
