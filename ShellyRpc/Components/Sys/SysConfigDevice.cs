using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Information about the device in the system configuration.
/// </summary>
public class SysConfigDevice
{
	/// <summary>
	///		Name of the device, <c>null</c> if no name is set.
	/// </summary>
	[JsonPropertyName("name")]
	public string? Name { get; set; }

	/// <summary>
	///		<c>true</c> if the eco mode is enabled, which decreases the power consumption at the cost of execution speed
	///		and network latency, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("eco_mode")]
	public bool EcoMode { get; set; }

	/// <summary>
	///		MAC address of the device.
	/// </summary>
	[JsonPropertyName("mac")]
	public string Mac { get; set; } = string.Empty;

	/// <summary>
	///		Id of the firmware of the device.
	/// </summary>
	[JsonPropertyName("fw_id")]
	public string FirmwareId { get; set; } = string.Empty;

	/// <summary>
	///		Name of the device profile. Only reported by multi-profile devices.
	/// </summary>
	[JsonPropertyName("profile")]
	public string? Profile { get; set; }

	/// <summary>
	///		<c>true</c> if the device is shown in "Discovered devices", <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("discoverable")]
	public bool Discoverable { get; set; }

	/// <summary>
	///		Type of the enabled add-on board, <c>null</c> if none is enabled. Only reported by devices with add-on
	///		support.
	/// </summary>
	[JsonPropertyName("addon_type")]
	public string? AddonType { get; set; }

	/// <summary>
	///		<c>true</c> if the system button toggles the outputs, <c>false</c> otherwise. Not reported by every device.
	/// </summary>
	[JsonPropertyName("sys_btn_toggle")]
	public bool? SystemButtonToggle { get; set; }

	/// <summary>
	///		<c>true</c> if the validity period of TLS certificates is checked for outbound connections, <c>false</c>
	///		otherwise. Available since firmware 2.0.0.
	/// </summary>
	[JsonPropertyName("tls_check_cert_validity_time")]
	public bool? TlsCheckCertificateValidityTime { get; set; }

	/// <summary>
	///		<c>true</c> if additional security measures are enforced, <c>false</c> otherwise. Available since firmware
	///		2.0.0.
	/// </summary>
	[JsonPropertyName("enhanced_security")]
	public bool? EnhancedSecurity { get; set; }
}
