using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Switch;

/// <summary>
///		Result of a state change of a Switch component instance, as returned by Switch.Set and Switch.Toggle.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Switch#switchset
/// </summary>
public class SwitchSetResult
{
	/// <summary>
	///		<c>true</c> if the switch was on before the state change, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("was_on")]
	public bool WasOn { get; set; }
}
