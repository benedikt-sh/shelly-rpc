using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Changes to the information about the device in the system configuration.
/// </summary>
public class SysConfigDeviceUpdate
{
	/// <summary>
	///		Name of the device, <c>null</c> removes it.
	/// </summary>
	[JsonPropertyName("name")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> Name { get; set; }

	/// <summary>
	///		<c>true</c> to enable the eco mode, which decreases the power consumption at the cost of execution speed and
	///		network latency, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("eco_mode")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> EcoMode { get; set; }

	/// <summary>
	///		<c>true</c> to show the device in "Discovered devices", <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("discoverable")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> Discoverable { get; set; }

	/// <summary>
	///		Type of the add-on board to enable, <c>null</c> disables it. Only supported by devices with add-on support.
	/// </summary>
	[JsonPropertyName("addon_type")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> AddonType { get; set; }

	/// <summary>
	///		<c>true</c> to toggle the outputs with the system button, <c>false</c> otherwise. Not supported by every
	///		device.
	/// </summary>
	[JsonPropertyName("sys_btn_toggle")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> SystemButtonToggle { get; set; }

	/// <summary>
	///		<c>true</c> to check the validity period of TLS certificates for outbound connections, <c>false</c>
	///		otherwise. Can only be disabled while the enhanced security is disabled. Available since firmware 2.0.0.
	/// </summary>
	[JsonPropertyName("tls_check_cert_validity_time")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> TlsCheckCertificateValidityTime { get; set; }

	/// <summary>
	///		<c>true</c> to enforce additional security measures. Can only be disabled again by a factory reset.
	///		Available since firmware 2.0.0.
	/// </summary>
	[JsonPropertyName("enhanced_security")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> EnhancedSecurity { get; set; }
}
