using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Shelly;

/// <summary>
///		Information about the device, as returned by Shelly.GetDeviceInfo.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellygetdeviceinfo
/// </summary>
public class DeviceInfo
{
	/// <summary>
	///		Name of the device, <c>null</c> if no name is set. Not part of the documented response.
	/// </summary>
	[JsonPropertyName("name")]
	public string? Name { get; set; }

	/// <summary>
	///		Id of the device. Also used as the digest authentication realm.
	/// </summary>
	[JsonPropertyName("id")]
	public string Id { get; set; } = string.Empty;

	/// <summary>
	///		MAC address of the device.
	/// </summary>
	[JsonPropertyName("mac")]
	public string Mac { get; set; } = string.Empty;

	/// <summary>
	///		Not part of the documented response.
	/// </summary>
	[JsonPropertyName("slot")]
	public int? Slot { get; set; }

	/// <summary>
	///		Model of the device.
	/// </summary>
	[JsonPropertyName("model")]
	public string Model { get; set; } = string.Empty;

	/// <summary>
	///		Generation of the device.
	/// </summary>
	[JsonPropertyName("gen")]
	public int Generation { get; set; }

	/// <summary>
	///		Id of the firmware of the device.
	/// </summary>
	[JsonPropertyName("fw_id")]
	public string FirmwareId { get; set; } = string.Empty;

	/// <summary>
	///		Version of the firmware of the device.
	/// </summary>
	[JsonPropertyName("ver")]
	public string Version { get; set; } = string.Empty;

	/// <summary>
	///		Application name.
	/// </summary>
	[JsonPropertyName("app")]
	public string App { get; set; } = string.Empty;

	/// <summary>
	///		Name of the device profile. Only reported by multi-profile devices.
	/// </summary>
	[JsonPropertyName("profile")]
	public string? Profile { get; set; }

	/// <summary>
	///		<c>true</c> if authentication is enabled, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("auth_en")]
	public bool AuthEnabled { get; set; }

	/// <summary>
	///		Name of the authentication domain, <c>null</c> if authentication is not enabled.
	/// </summary>
	[JsonPropertyName("auth_domain")]
	public string? AuthDomain { get; set; }

	/// <summary>
	///		<c>false</c> if the device is hidden from "Discovered devices". Only reported when <c>false</c>, so
	///		<c>null</c> means the device is discoverable.
	/// </summary>
	[JsonPropertyName("discoverable")]
	public bool? Discoverable { get; set; }

	/// <summary>
	///		Provisioning state of the device: <c>pending</c>, <c>confirmed</c>, <c>complete</c> or <c>locked</c>.
	///		Available since firmware 1.7.5.
	/// </summary>
	[JsonPropertyName("provision")]
	public string? Provision { get; set; }

	/// <summary>
	///		Cloud key of the device. Only reported when extra identifying information is requested.
	/// </summary>
	[JsonPropertyName("key")]
	public string? Key { get; set; }

	/// <summary>
	///		Batch used to provision the device. Only reported when extra identifying information is requested.
	/// </summary>
	[JsonPropertyName("batch")]
	public string? Batch { get; set; }

	/// <summary>
	///		Shelly internal flags. Only reported when extra identifying information is requested.
	/// </summary>
	[JsonPropertyName("fw_sbits")]
	public string? FirmwareFlags { get; set; }

	/// <summary>
	///		Not part of the documented response. Only reported by some devices.
	/// </summary>
	[JsonPropertyName("matter")]
	public bool? Matter { get; set; }

	/// <summary>
	///		Not part of the documented response. Only reported by some devices.
	/// </summary>
	[JsonPropertyName("enhanced_security")]
	public bool? EnhancedSecurity { get; set; }
}
