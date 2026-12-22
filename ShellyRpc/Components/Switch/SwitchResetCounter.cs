using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Switch;

/// <summary>
///		Value of a counter before it was reset.
/// </summary>
public class SwitchResetCounter
{
	/// <summary>
	///		Last value of the counter.
	/// </summary>
	[JsonPropertyName("total")]
	public double Total { get; set; }
}
