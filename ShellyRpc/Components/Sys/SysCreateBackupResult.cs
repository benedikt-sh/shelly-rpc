using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Result of the creation of a backup, as returned by Sys.CreateBackup.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Sys#syscreatebackup
/// </summary>
public class SysCreateBackupResult
{
	/// <summary>
	///		Password required to restore the backup. Only reported if the backup is encrypted.
	/// </summary>
	[JsonPropertyName("key")]
	public string? Key { get; set; }

	/// <summary>
	///		<c>true</c> if the device has to be restarted to create the backup, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("restart_required")]
	public bool RestartRequired { get; set; }
}
