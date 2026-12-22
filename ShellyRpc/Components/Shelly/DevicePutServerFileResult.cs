using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Shelly;

/// <summary>
///		Result of the upload or removal of a certificate or key of the HTTPS server, as returned by
///		Shelly.PutHTTPServerCert, Shelly.PutHTTPServerKey and Shelly.PutHTTPServerCABundle.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/General/CustomHTTPSCertificates
/// </summary>
public class DevicePutServerFileResult
{
	/// <summary>
	///		Size of the file in bytes, <c>null</c> if it was removed.
	/// </summary>
	[JsonPropertyName("len")]
	public int? Length { get; set; }

	/// <summary>
	///		<c>true</c> if a reboot is required to apply the change. <c>false</c> as long as the device has no matching
	///		pair of certificate and key.
	/// </summary>
	[JsonPropertyName("restart_required")]
	public bool RestartRequired { get; set; }
}
