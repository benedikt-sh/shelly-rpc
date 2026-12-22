using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Result of the upload of a chunk, as returned by Sys.UploadBackup and Sys.UploadDefaultConfig.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Sys#sysuploadbackup
/// </summary>
public class SysUploadResult
{
	/// <summary>
	///		Information about the uploaded archive. Only reported for the final chunk.
	/// </summary>
	[JsonPropertyName("manifest")]
	public SysBackupManifest? Manifest { get; set; }
}
