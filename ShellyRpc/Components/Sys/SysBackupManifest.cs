using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Information about the archive of a backup or a default configuration.
/// </summary>
public class SysBackupManifest
{
	/// <summary>
	///		Unix timestamp (UTC) of the creation of the archive.
	/// </summary>
	[JsonPropertyName("created_at")]
	public long CreatedAt { get; set; }

	/// <summary>
	///		Version of the firmware of the source device.
	/// </summary>
	[JsonPropertyName("fw_ver")]
	public string FirmwareVersion { get; set; } = string.Empty;

	/// <summary>
	///		Model of the source device.
	/// </summary>
	[JsonPropertyName("model")]
	public string Model { get; set; } = string.Empty;

	/// <summary>
	///		Application name of the source device.
	/// </summary>
	[JsonPropertyName("app_name")]
	public string AppName { get; set; } = string.Empty;

	/// <summary>
	///		Name of the source device.
	/// </summary>
	[JsonPropertyName("device_name")]
	public string DeviceName { get; set; } = string.Empty;

	/// <summary>
	///		<c>true</c> if a key is required to restore the archive, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("encrypt")]
	public bool Encrypted { get; set; }
}
