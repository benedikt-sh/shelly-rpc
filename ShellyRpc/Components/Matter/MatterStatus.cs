using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Matter;

/// <summary>
///		Status of the Matter component, as returned by Matter.GetStatus.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Matter#status
/// </summary>
public class MatterStatus
{
	/// <summary>
	///		Number of Matter fabrics the device has joined.
	/// </summary>
	[JsonPropertyName("num_fabrics")]
	public int FabricCount { get; set; }

	/// <summary>
	///		<c>true</c> if the device can be added to a Matter fabric, <c>false</c> if it has already joined one or the
	///		time for adding it has expired.
	/// </summary>
	[JsonPropertyName("commissionable")]
	public bool Commissionable { get; set; }
}
