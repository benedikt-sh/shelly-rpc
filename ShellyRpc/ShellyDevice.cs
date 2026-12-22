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

internal sealed class ShellyDevice(RpcHttpClient httpClient)
	: IShellyDevice
{
	public IShellyClient Shelly { get; } = new ShellyClient(httpClient);

	public ISwitchClient Switch { get; } = new SwitchClient(httpClient);

	public ISysClient Sys { get; } = new SysClient(httpClient);

	public IWiFiClient WiFi { get; } = new WiFiClient(httpClient);

	public ICloudClient Cloud { get; } = new CloudClient(httpClient);

	public IMqttClient Mqtt { get; } = new MqttClient(httpClient);

	public IWsClient Ws { get; } = new WsClient(httpClient);

	public IBleClient Ble { get; } = new BleClient(httpClient);

	public IMatterClient Matter { get; } = new MatterClient(httpClient);

	public IPlugsUiClient PlugsUi { get; } = new PlugsUiClient(httpClient);

	public IScriptClient Script { get; } = new ScriptClient(httpClient);

	public IKvsClient Kvs { get; } = new KvsClient(httpClient);

	public IScheduleClient Schedule { get; } = new ScheduleClient(httpClient);

	public IWebhookClient Webhook { get; } = new WebhookClient(httpClient);

	public IHttpServiceClient Http { get; } = new HttpServiceClient(httpClient);
}
