using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Firmware update available for the device.
/// </summary>
public class SysAvailableUpdate
{
	/// <summary>
	///		Firmware version of the update.
	/// </summary>
	[JsonPropertyName("version")]
	public string Version { get; set; } = string.Empty;

	/// <summary>
	///		Number of remaining steps of an update that is installed in several steps. Only reported for such updates.
	/// </summary>
	[JsonPropertyName("nsteps")]
	public int? RemainingSteps { get; set; }
}
