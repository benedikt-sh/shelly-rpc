using System.Text.Json;
using System.Text.Json.Serialization;
using ShellyRpc.Components.Ble;
using ShellyRpc.Components.Cloud;
using ShellyRpc.Components.Matter;
using ShellyRpc.Components.Mqtt;
using ShellyRpc.Components.PlugsUi;
using ShellyRpc.Components.Switch;
using ShellyRpc.Components.Sys;
using ShellyRpc.Components.WiFi;
using ShellyRpc.Components.Ws;

namespace ShellyRpc.Components.Shelly;

/// <summary>
///		Status of all components of the device, as returned by Shelly.GetStatus.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellygetstatus
/// </summary>
public class DeviceStatus
{
	/// <summary>
	///		Status of the Sys component.
	/// </summary>
	[JsonPropertyName("sys")]
	public SysStatus Sys { get; set; } = new SysStatus();

	/// <summary>
	///		Status of the WiFi component.
	/// </summary>
	[JsonPropertyName("wifi")]
	public WiFiStatus WiFi { get; set; } = new WiFiStatus();

	/// <summary>
	///		Status of the Cloud component.
	/// </summary>
	[JsonPropertyName("cloud")]
	public CloudStatus Cloud { get; set; } = new CloudStatus();

	/// <summary>
	///		Status of the MQTT component.
	/// </summary>
	[JsonPropertyName("mqtt")]
	public MqttStatus Mqtt { get; set; } = new MqttStatus();

	/// <summary>
	///		Status of the Ws component.
	/// </summary>
	[JsonPropertyName("ws")]
	public WsStatus Ws { get; set; } = new WsStatus();

	/// <summary>
	///		Status of the BLE component.
	/// </summary>
	[JsonPropertyName("ble")]
	public BleStatus Ble { get; set; } = new BleStatus();

	/// <summary>
	///		Status of the switch component.
	/// </summary>
	[JsonPropertyName("switch:0")]
	public SwitchStatus Switch0 { get; set; } = new SwitchStatus();

	/// <summary>
	///		Status of the PLUGS_UI component, <c>null</c> if the device does not have it.
	/// </summary>
	[JsonPropertyName("plugs_ui")]
	public PlugsUiStatus? PlugsUi { get; set; }

	/// <summary>
	///		Status of the Matter component, <c>null</c> if the device does not have it.
	/// </summary>
	[JsonPropertyName("matter")]
	public MatterStatus? Matter { get; set; }

	/// <summary>
	///		Status of all other components by their key, for example <c>script:1</c>.
	/// </summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement> OtherComponents { get; set; } = new Dictionary<string, JsonElement>();
}
