using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Switch;

/// <summary>
///		Result of a state change of all Switch component instances that at least one of them rejected, as returned by
///		Switch.SetAll.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Switch#switchsetall
/// </summary>
public class SwitchSetAllResult
{
	/// <summary>
	///		One entry per Switch component instance in ascending order of the ids, <c>null</c> if the instance accepted
	///		the state change.
	/// </summary>
	[JsonPropertyName("results")]
	public SwitchSetAllError?[] Results { get; set; } = [];
}
