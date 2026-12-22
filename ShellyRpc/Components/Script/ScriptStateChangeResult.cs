using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Script;

/// <summary>
///		Result of a state change of a script, as returned by Script.Start and Script.Stop.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Script#scriptstart
/// </summary>
public class ScriptStateChangeResult
{
	/// <summary>
	///		<c>true</c> if the script was running before the state change, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("was_running")]
	public bool WasRunning { get; set; }
}
