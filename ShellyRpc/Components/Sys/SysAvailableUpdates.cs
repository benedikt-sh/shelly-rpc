using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Firmware updates available for the device.
/// </summary>
public class SysAvailableUpdates
{
	/// <summary>
	///		Available stable update, <c>null</c> if there is none.
	/// </summary>
	[JsonPropertyName("stable")]
	public SysAvailableUpdate? Stable { get; set; }

	/// <summary>
	///		Available beta update, <c>null</c> if there is none.
	/// </summary>
	[JsonPropertyName("beta")]
	public SysAvailableUpdate? Beta { get; set; }
}
