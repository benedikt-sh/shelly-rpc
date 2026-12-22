using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		State of the configuration backup of the device.
/// </summary>
public class SysBackup
{
	/// <summary>
	///		Unix timestamp (UTC) of the creation of the backup. Only reported if there is a backup.
	/// </summary>
	[JsonPropertyName("created")]
	public long? Created { get; set; }

	/// <summary>
	///		Reason why the last backup failed. Only reported if it failed.
	/// </summary>
	[JsonPropertyName("error")]
	public string? Error { get; set; }

	/// <summary>
	///		Path to download the backup from. Only reported if there is a backup.
	/// </summary>
	[JsonPropertyName("href")]
	public string? Href { get; set; }
}
