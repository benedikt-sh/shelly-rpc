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
///		Configuration of all components of the device, as returned by Shelly.GetConfig.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellygetconfig
/// </summary>
public class DeviceConfig
{
	/// <summary>
	///		Configuration of the Sys component.
	/// </summary>
	[JsonPropertyName("sys")]
	public SysConfig Sys { get; set; } = new SysConfig();

	/// <summary>
	///		Configuration of the WiFi component.
	/// </summary>
	[JsonPropertyName("wifi")]
	public WiFiConfig WiFi { get; set; } = new WiFiConfig();

	/// <summary>
	///		Configuration of the Cloud component.
	/// </summary>
	[JsonPropertyName("cloud")]
	public CloudConfig Cloud { get; set; } = new CloudConfig();

	/// <summary>
	///		Configuration of the MQTT component.
	/// </summary>
	[JsonPropertyName("mqtt")]
	public MqttConfig Mqtt { get; set; } = new MqttConfig();

	/// <summary>
	///		Configuration of the Ws component.
	/// </summary>
	[JsonPropertyName("ws")]
	public WsConfig Ws { get; set; } = new WsConfig();

	/// <summary>
	///		Configuration of the BLE component.
	/// </summary>
	[JsonPropertyName("ble")]
	public BleConfig Ble { get; set; } = new BleConfig();

	/// <summary>
	///		Configuration of the switch component.
	/// </summary>
	[JsonPropertyName("switch:0")]
	public SwitchConfig Switch0 { get; set; } = new SwitchConfig();

	/// <summary>
	///		Configuration of the PLUGS_UI component, <c>null</c> if the device does not have it.
	/// </summary>
	[JsonPropertyName("plugs_ui")]
	public PlugsUiConfig? PlugsUi { get; set; }

	/// <summary>
	///		Configuration of the Matter component, <c>null</c> if the device does not have it.
	/// </summary>
	[JsonPropertyName("matter")]
	public MatterConfig? Matter { get; set; }

	/// <summary>
	///		Configuration of all other components by their key, for example <c>script:1</c>.
	/// </summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement> OtherComponents { get; set; } = new Dictionary<string, JsonElement>();
}
