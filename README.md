# shelly-rpc

Unofficial .NET client for the local RPC API of Shelly Gen2 and newer devices.

Not affiliated with or endorsed by Shelly Group.

## Installation

```bash
dotnet add package ShellyRpc
```

## Usage

### With dependency injection

```csharp
services.AddShellyRpc();

IShellyClientFactory factory = serviceProvider.GetRequiredService<IShellyClientFactory>();
```

### Without dependency injection

```csharp
using var factory = new ShellyClientFactory();
```

### Calling a device

Both factories work the same way. Create one device per Shelly and call its components:

```csharp
IShellyDevice plug = factory.Create(
	new ShellyDeviceConfiguration
	{
		BaseUrl  = "http://192.168.1.10",
		Password = "secret",
	}
);

SwitchStatus status = await plug.Switch.GetSwitchStatusAsync();
```

`Username` defaults to `admin`. `RequestTimeout` defaults to one second.

### Changing the configuration

Only the fields that are set are sent to the device. `null` resets a field:

```csharp
SetConfigResult result = await plug.Switch.SetSwitchConfigAsync(
	new SwitchConfigUpdate
	{
		AutoOff      = true,
		AutoOffDelay = 300,
		PowerLimit   = null,
	}
);
```

## Supported methods

- `Shelly.GetDeviceInfo`
- `Shelly.GetStatus`
- `Shelly.GetConfig`
- `Shelly.ListMethods`
- `Shelly.ListTimezones`
- `Shelly.DetectLocation`
- `Shelly.CheckForUpdate`
- `Shelly.Update`
- `Shelly.FactoryReset`
- `Shelly.ResetWiFiConfig`
- `Shelly.Reboot`
- `Shelly.SetAuth`
- `Shelly.PutUserCA`
- `Shelly.PutTLSClientCert`
- `Shelly.PutTLSClientKey`
- `Shelly.PutHTTPServerCert`
- `Shelly.PutHTTPServerKey`
- `Shelly.PutHTTPServerCABundle`
- `Shelly.GetComponents`
- `Switch.GetStatus`
- `Switch.GetConfig`
- `Switch.SetConfig`
- `Switch.Set`
- `Switch.Toggle`
- `Switch.SetAll`
- `Switch.ResetCounters`
- `Sys.GetStatus`
- `Sys.GetConfig`
- `Sys.SetConfig`
- `Sys.SetTime`
- `Sys.StartDiscovery`
- `Sys.StopDiscovery`
- `Sys.CreateBackup`
- `Sys.DownloadBackup`
- `Sys.UploadBackup`
- `Sys.RestoreBackup`
- `Sys.CreateDefaultConfig`
- `Sys.UploadDefaultConfig`
- `Sys.ApplyDefaultConfig`
- `Sys.ClearDefaultConfig`
- `WiFi.GetStatus`
- `WiFi.GetConfig`
- `WiFi.SetConfig`
- `WiFi.Scan`
- `WiFi.ListAPClients`
- `Cloud.GetStatus`
- `Cloud.GetConfig`
- `Cloud.SetConfig`
- `MQTT.GetStatus`
- `MQTT.GetConfig`
- `MQTT.SetConfig`
- `Ws.GetStatus`
- `Ws.GetConfig`
- `Ws.SetConfig`
- `BLE.GetStatus`
- `BLE.GetConfig`
- `BLE.SetConfig`
- `BLE.CloudRelay.List`
- `BLE.CloudRelay.ListInfos`
- `BLE.StartPairing`
- `BLE.StopPairing`
- `BLE.ListPairedDevices`
- `BLE.DeletePairedDevice`
- `BLE.AdvertiseOnce`
- `BLE.SendBTHomeCommand`
- `Matter.GetStatus`
- `Matter.GetConfig`
- `Matter.SetConfig`
- `Matter.GetSetupCode`
- `Matter.FactoryReset`
- `PLUGS_UI.GetStatus`
- `PLUGS_UI.GetConfig`
- `PLUGS_UI.SetConfig`
- `Script.GetStatus`
- `Script.GetConfig`
- `Script.SetConfig`
- `Script.List`
- `Script.Create`
- `Script.Delete`
- `Script.Start`
- `Script.Stop`
- `Script.PutCode`
- `Script.GetCode`
- `Script.Eval`
- `KVS.Get`
- `KVS.GetMany`
- `KVS.List`
- `KVS.Set`
- `KVS.Delete`
- `Schedule.List`
- `Schedule.Create`
- `Schedule.Update`
- `Schedule.Delete`
- `Schedule.DeleteAll`
- `Schedule.Eval`
- `Webhook.ListSupported`
- `Webhook.ListAllSupported`
- `Webhook.List`
- `Webhook.Create`
- `Webhook.Update`
- `Webhook.Delete`
- `Webhook.DeleteAll`
- `HTTP.GET`
- `HTTP.POST`
- `HTTP.Request`
