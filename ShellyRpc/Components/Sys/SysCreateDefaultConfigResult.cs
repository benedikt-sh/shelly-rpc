using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Result of the creation of a default configuration, as returned by Sys.CreateDefaultConfig.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Sys#syscreatedefaultconfig
/// </summary>
public class SysCreateDefaultConfigResult
{
	/// <summary>
	///		<c>true</c> if the device has to be restarted to create the default configuration, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("restart_required")]
	public bool RestartRequired { get; set; }
}
