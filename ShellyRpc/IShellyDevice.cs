using ShellyRpc.Components.Ble;
using ShellyRpc.Components.Cloud;
using ShellyRpc.Components.Matter;
using ShellyRpc.Components.Mqtt;
using ShellyRpc.Components.Shelly;
using ShellyRpc.Components.Switch;
using ShellyRpc.Components.Sys;
using ShellyRpc.Components.WiFi;
using ShellyRpc.Components.Ws;

namespace ShellyRpc;

/// <summary>
///		A single Shelly Gen2+ device. Each property gives access to the RPC methods of one component.
/// </summary>
public interface IShellyDevice
{
	/// <summary>
	///		Methods of the Shelly service, e.g. Shelly.GetDeviceInfo.
	/// </summary>
	IShellyClient Shelly { get; }

	/// <summary>
	///		Methods of the Switch component, e.g. Switch.GetStatus.
	/// </summary>
	ISwitchClient Switch { get; }

	/// <summary>
	///		Methods of the Sys component, e.g. Sys.GetStatus.
	/// </summary>
	ISysClient Sys { get; }

	/// <summary>
	///		Methods of the WiFi component, e.g. WiFi.GetStatus.
	/// </summary>
	IWiFiClient WiFi { get; }

	/// <summary>
	///		Methods of the Cloud component, e.g. Cloud.GetStatus.
	/// </summary>
	ICloudClient Cloud { get; }

	/// <summary>
	///		Methods of the MQTT component, e.g. MQTT.GetStatus.
	/// </summary>
	IMqttClient Mqtt { get; }

	/// <summary>
	///		Methods of the Ws component, e.g. Ws.GetStatus.
	/// </summary>
	IWsClient Ws { get; }

	/// <summary>
	///		Methods of the BLE component, e.g. BLE.GetStatus.
	/// </summary>
	IBleClient Ble { get; }

	/// <summary>
	///		Methods of the Matter component, e.g. Matter.GetStatus.
	/// </summary>
	IMatterClient Matter { get; }
}
