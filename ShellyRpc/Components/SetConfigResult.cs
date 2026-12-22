using System.Text.Json.Serialization;

namespace ShellyRpc.Components;

/// <summary>
///		Result of a configuration change, as returned by the SetConfig methods of the components.
/// </summary>
public class SetConfigResult
{
	/// <summary>
	///		<c>true</c> if the device has to be restarted to apply the change, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("restart_required")]
	public bool RestartRequired { get; set; }
}
