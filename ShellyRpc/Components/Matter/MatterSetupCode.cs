using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Matter;

/// <summary>
///		Codes to add the device to a Matter fabric, as returned by Matter.GetSetupCode.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Matter#mattergetsetupcode
/// </summary>
public class MatterSetupCode
{
	/// <summary>
	///		Content of the QR code.
	/// </summary>
	[JsonPropertyName("qr_code")]
	public string QrCode { get; set; } = string.Empty;

	/// <summary>
	///		Code for entering it manually.
	/// </summary>
	[JsonPropertyName("manual_code")]
	public string ManualCode { get; set; } = string.Empty;
}
