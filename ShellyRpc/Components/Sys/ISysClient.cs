namespace ShellyRpc.Components.Sys;

public interface ISysClient
{
	/// <summary>
	///		Implements the Sys.GetStatus API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Sys#sysgetstatus
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="SysStatus"/> encoded system status.</returns>
	Task<SysStatus> GetSysStatusAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the Sys.GetConfig API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Sys#sysgetconfig
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="SysConfig"/> encoded system config.</returns>
	Task<SysConfig> GetSysConfigAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the Sys.SetConfig API of the Shelly-RPC-API.
	///
	///		Fields that are not set keep their value.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Sys#syssetconfig
	/// </summary>
	/// <param name="config">The configuration fields to change.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="SetConfigResult"/> encoded result of the configuration change.</returns>
	Task<SetConfigResult> SetSysConfigAsync(
		SysConfigUpdate config,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Sys.SetTime API of the Shelly-RPC-API.
	///
	///		The time is overwritten by the next synchronization with a time server.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Sys#syssettime
	/// </summary>
	/// <param name="unixTime">The Unix timestamp (UTC) in seconds, with up to three decimal places for milliseconds.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	Task SetTimeAsync(
		double unixTime,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Sys.StartDiscovery API of the Shelly-RPC-API.
	///
	///		Scans the local network for other Shelly devices. The results are sent as events, which are not available
	///		over HTTP. Available since firmware 2.2.0.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Sys#sysstartdiscovery
	/// </summary>
	/// <param name="duration">The duration of the scan in seconds, from 5 to 60.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	Task StartDiscoveryAsync(
		int duration = 10,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Sys.StopDiscovery API of the Shelly-RPC-API.
	///
	///		Available since firmware 2.2.0.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Sys#sysstopdiscovery
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	Task StopDiscoveryAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the Sys.CreateBackup API of the Shelly-RPC-API.
	///
	///		The backup is created by the next restart. Available since firmware 2.2.0.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Sys#syscreatebackup
	/// </summary>
	/// <param name="encrypt"><c>true</c> to encrypt the backup with a generated key, <c>false</c> otherwise.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="SysCreateBackupResult"/> encoded result of the creation.</returns>
	Task<SysCreateBackupResult> CreateBackupAsync(
		bool encrypt = false,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Sys.DownloadBackup API of the Shelly-RPC-API.
	///
	///		Available since firmware 2.2.0.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Sys#sysdownloadbackup
	/// </summary>
	/// <param name="offset">The offset of the chunk in bytes.</param>
	/// <param name="length">The maximum number of bytes to read.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="SysDownloadBackupResult"/> encoded chunk of the backup.</returns>
	Task<SysDownloadBackupResult> DownloadBackupAsync(
		long offset,
		int length,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Sys.UploadBackup API of the Shelly-RPC-API.
	///
	///		The chunks have to be uploaded in order and without gaps. Available since firmware 2.2.0.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Sys#sysuploadbackup
	/// </summary>
	/// <param name="offset">The offset of the chunk in bytes. <c>0</c> starts a new upload.</param>
	/// <param name="data">The content of the chunk.</param>
	/// <param name="final"><c>true</c> if this is the last chunk, <c>false</c> otherwise.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="SysUploadResult"/> encoded information about the uploaded archive, <c>null</c> if the device returns none.</returns>
	Task<SysUploadResult?> UploadBackupAsync(
		long offset,
		byte[] data,
		bool final,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Sys.RestoreBackup API of the Shelly-RPC-API.
	///
	///		Replaces all data on the device with the uploaded backup and restarts the device. Available since firmware
	///		2.2.0.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Sys#sysrestorebackup
	/// </summary>
	/// <param name="key">The key to decrypt the archive. Required if the archive is encrypted. Optional</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	Task RestoreBackupAsync(
		string? key = null,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Sys.CreateDefaultConfig API of the Shelly-RPC-API.
	///
	///		The current configuration is installed as default configuration by the next restart. Available since
	///		firmware 2.2.0.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Sys#syscreatedefaultconfig
	/// </summary>
	/// <param name="password">The password of the default configuration.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="SysCreateDefaultConfigResult"/> encoded result of the creation.</returns>
	Task<SysCreateDefaultConfigResult> CreateDefaultConfigAsync(
		string password,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Sys.UploadDefaultConfig API of the Shelly-RPC-API.
	///
	///		The chunks have to be uploaded in order and without gaps. Available since firmware 2.2.0.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Sys#sysuploaddefaultconfig
	/// </summary>
	/// <param name="password">The password of the default configuration.</param>
	/// <param name="offset">The offset of the chunk in bytes. <c>0</c> starts a new upload.</param>
	/// <param name="data">The content of the chunk.</param>
	/// <param name="final"><c>true</c> if this is the last chunk, <c>false</c> otherwise.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="SysUploadResult"/> encoded information about the uploaded archive, <c>null</c> if the device returns none.</returns>
	Task<SysUploadResult?> UploadDefaultConfigAsync(
		string password,
		long offset,
		byte[] data,
		bool final,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Sys.ApplyDefaultConfig API of the Shelly-RPC-API.
	///
	///		Installs the uploaded archive as default configuration. Available since firmware 2.2.0.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Sys#sysapplydefaultconfig
	/// </summary>
	/// <param name="password">The password of the default configuration.</param>
	/// <param name="key">The key to decrypt the archive. Required if the archive is encrypted. Optional</param>
	/// <param name="requestTimeout">The timeout of this request. Defaults to <see cref="ShellyDeviceConfiguration.RequestTimeout"/>, which can be too short for this method.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	Task ApplyDefaultConfigAsync(
		string password,
		string? key = null,
		TimeSpan? requestTimeout = null,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Sys.ClearDefaultConfig API of the Shelly-RPC-API.
	///
	///		Available since firmware 2.2.0.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Sys#syscleardefaultconfig
	/// </summary>
	/// <param name="password">The password of the default configuration.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	Task ClearDefaultConfigAsync(
		string password,
		CancellationToken cancellationToken = default
	);
}
