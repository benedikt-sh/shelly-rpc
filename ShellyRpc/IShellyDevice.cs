using ShellyRpc.Components.Ble;
using ShellyRpc.Components.Cloud;
using ShellyRpc.Components.Http;
using ShellyRpc.Components.Kvs;
using ShellyRpc.Components.Matter;
using ShellyRpc.Components.Mqtt;
using ShellyRpc.Components.PlugsUi;
using ShellyRpc.Components.Schedule;
using ShellyRpc.Components.Script;
using ShellyRpc.Components.Shelly;
using ShellyRpc.Components.Switch;
using ShellyRpc.Components.Sys;
using ShellyRpc.Components.Webhook;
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

	/// <summary>
	///		Methods of the PLUGS_UI component, e.g. PLUGS_UI.GetStatus.
	/// </summary>
	IPlugsUiClient PlugsUi { get; }

	/// <summary>
	///		Methods of the Script component, e.g. Script.GetStatus.
	/// </summary>
	IScriptClient Script { get; }

	/// <summary>
	///		Methods of the KVS service, e.g. KVS.Get.
	/// </summary>
	IKvsClient Kvs { get; }

	/// <summary>
	///		Methods of the Schedule service, e.g. Schedule.List.
	/// </summary>
	IScheduleClient Schedule { get; }

	/// <summary>
	///		Methods of the Webhook service, e.g. Webhook.List.
	/// </summary>
	IWebhookClient Webhook { get; }

	/// <summary>
	///		Methods of the HTTP service, e.g. HTTP.GET.
	/// </summary>
	IHttpServiceClient Http { get; }
}
