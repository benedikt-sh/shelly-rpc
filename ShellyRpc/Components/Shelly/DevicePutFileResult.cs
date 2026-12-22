using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Shelly;

/// <summary>
///		Result of the upload of a certificate or key for outbound connections, as returned by Shelly.PutUserCA,
///		Shelly.PutTLSClientCert and Shelly.PutTLSClientKey.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellyputuserca
/// </summary>
public class DevicePutFileResult
{
	/// <summary>
	///		Size of the file in bytes.
	/// </summary>
	[JsonPropertyName("len")]
	public int Length { get; set; }
}
