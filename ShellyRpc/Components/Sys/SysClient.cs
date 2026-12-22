using System.Text.Json;

namespace ShellyRpc.Components.Sys;

internal sealed class SysClient(RpcHttpClient httpClient)
	: ISysClient
{
	private const string GetSysStatusRoute = "/rpc/Sys.GetStatus";

	private const string GetSysConfigRoute = "/rpc/Sys.GetConfig";

	private const string SetSysConfigRoute = "/rpc/Sys.SetConfig";

	private const string SetTimeRoute = "/rpc/Sys.SetTime";

	private const string StartDiscoveryRoute = "/rpc/Sys.StartDiscovery";

	private const string StopDiscoveryRoute = "/rpc/Sys.StopDiscovery";

	private const string CreateBackupRoute = "/rpc/Sys.CreateBackup";

	private const string DownloadBackupRoute = "/rpc/Sys.DownloadBackup?offset={0}&len={1}";

	private const string UploadBackupRoute = "/rpc/Sys.UploadBackup";

	private const string RestoreBackupRoute = "/rpc/Sys.RestoreBackup";

	private const string CreateDefaultConfigRoute = "/rpc/Sys.CreateDefaultConfig";

	private const string UploadDefaultConfigRoute = "/rpc/Sys.UploadDefaultConfig";

	private const string ApplyDefaultConfigRoute = "/rpc/Sys.ApplyDefaultConfig";

	private const string ClearDefaultConfigRoute = "/rpc/Sys.ClearDefaultConfig";

	/// <inheritdoc />
	public async Task<SysStatus> GetSysStatusAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetSysStatusRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.SysStatus
			)
			?? throw new DeserializationException(GetSysStatusRoute);
	}

	/// <inheritdoc />
	public async Task<SysConfig> GetSysConfigAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetSysConfigRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.SysConfig
			)
			?? throw new DeserializationException(GetSysConfigRoute);
	}

	/// <inheritdoc />
	public async Task<SetConfigResult> SetSysConfigAsync(
		SysConfigUpdate config,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				SetSysConfigRoute,
				new SysSetConfigParameters
				{
					Config = config,
				},
				ShellyRpcJsonSerializerContext.Default.SysSetConfigParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.SetConfigResult
			)
			?? throw new DeserializationException(SetSysConfigRoute);
	}

	/// <inheritdoc />
	public async Task SetTimeAsync(
		double unixTime,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				SetTimeRoute,
				new SysSetTimeParameters
				{
					UnixTime = unixTime,
				},
				ShellyRpcJsonSerializerContext.Default.SysSetTimeParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();
	}

	/// <inheritdoc />
	public async Task StartDiscoveryAsync(
		int duration = 10,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				StartDiscoveryRoute,
				new SysStartDiscoveryParameters
				{
					Duration = duration,
				},
				ShellyRpcJsonSerializerContext.Default.SysStartDiscoveryParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();
	}

	/// <inheritdoc />
	public async Task StopDiscoveryAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				StopDiscoveryRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();
	}

	/// <inheritdoc />
	public async Task<SysCreateBackupResult> CreateBackupAsync(
		bool encrypt = false,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				CreateBackupRoute,
				new SysCreateBackupParameters
				{
					Encrypt = encrypt,
				},
				ShellyRpcJsonSerializerContext.Default.SysCreateBackupParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.SysCreateBackupResult
			)
			?? throw new DeserializationException(CreateBackupRoute);
	}

	/// <inheritdoc />
	public async Task<SysDownloadBackupResult> DownloadBackupAsync(
		long offset,
		int length,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				DownloadBackupRoute
					.Replace("{0}", offset.ToString())
					.Replace("{1}", length.ToString()),
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.SysDownloadBackupResult
			)
			?? throw new DeserializationException(DownloadBackupRoute);
	}

	/// <inheritdoc />
	public async Task<SysUploadResult?> UploadBackupAsync(
		long offset,
		byte[] data,
		bool final,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				UploadBackupRoute,
				new SysUploadBackupParameters
				{
					Offset = offset,
					Data   = data,
					Final  = final,
				},
				ShellyRpcJsonSerializerContext.Default.SysUploadBackupParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
			await result.Content.ReadAsStringAsync(cancellationToken),
			ShellyRpcJsonSerializerContext.Default.SysUploadResult
		);
	}

	/// <inheritdoc />
	public async Task RestoreBackupAsync(
		string? key = null,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				RestoreBackupRoute,
				new SysRestoreBackupParameters
				{
					Key = key,
				},
				ShellyRpcJsonSerializerContext.Default.SysRestoreBackupParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();
	}

	/// <inheritdoc />
	public async Task<SysCreateDefaultConfigResult> CreateDefaultConfigAsync(
		string password,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				CreateDefaultConfigRoute,
				new SysCreateDefaultConfigParameters
				{
					Password = password,
				},
				ShellyRpcJsonSerializerContext.Default.SysCreateDefaultConfigParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.SysCreateDefaultConfigResult
			)
			?? throw new DeserializationException(CreateDefaultConfigRoute);
	}

	/// <inheritdoc />
	public async Task<SysUploadResult?> UploadDefaultConfigAsync(
		string password,
		long offset,
		byte[] data,
		bool final,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				UploadDefaultConfigRoute,
				new SysUploadDefaultConfigParameters
				{
					Password = password,
					Offset   = offset,
					Data     = data,
					Final    = final,
				},
				ShellyRpcJsonSerializerContext.Default.SysUploadDefaultConfigParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
			await result.Content.ReadAsStringAsync(cancellationToken),
			ShellyRpcJsonSerializerContext.Default.SysUploadResult
		);
	}

	/// <inheritdoc />
	public async Task ApplyDefaultConfigAsync(
		string password,
		string? key = null,
		TimeSpan? requestTimeout = null,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				ApplyDefaultConfigRoute,
				new SysApplyDefaultConfigParameters
				{
					Password = password,
					Key      = key,
				},
				ShellyRpcJsonSerializerContext.Default.SysApplyDefaultConfigParameters,
				requestTimeout,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();
	}

	/// <inheritdoc />
	public async Task ClearDefaultConfigAsync(
		string password,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				ClearDefaultConfigRoute,
				new SysClearDefaultConfigParameters
				{
					Password = password,
				},
				ShellyRpcJsonSerializerContext.Default.SysClearDefaultConfigParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();
	}
}
