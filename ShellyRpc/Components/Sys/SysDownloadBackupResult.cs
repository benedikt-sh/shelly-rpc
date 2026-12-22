using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Chunk of a backup, as returned by Sys.DownloadBackup.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Sys#sysdownloadbackup
/// </summary>
public class SysDownloadBackupResult
{
	/// <summary>
	///		Content of the chunk.
	/// </summary>
	[JsonPropertyName("data")]
	public byte[] Data { get; set; } = [];

	/// <summary>
	///		Number of bytes remaining after the chunk.
	/// </summary>
	[JsonPropertyName("left")]
	public long Left { get; set; }
}
