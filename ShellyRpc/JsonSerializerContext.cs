using System.Text.Json.Serialization;
using ShellyRpc.Components.Shelly;
using ShellyRpc.Components.Switch;
using ShellyRpc.Components.Sys;
using ShellyRpc.Components.WiFi;

namespace ShellyRpc;

[JsonSerializable(typeof(SwitchStatus))]
[JsonSerializable(typeof(SwitchStatusTemperature))]
[JsonSerializable(typeof(SwitchStatusEnergy))]
[JsonSerializable(typeof(SwitchStatusCounts))]
[JsonSerializable(typeof(SwitchConfig))]
[JsonSerializable(typeof(SwitchConfigCounts))]
[JsonSerializable(typeof(DeviceInfo))]
[JsonSerializable(typeof(SysStatus))]
[JsonSerializable(typeof(SysAvailableUpdates))]
[JsonSerializable(typeof(SysAvailableUpdate))]
[JsonSerializable(typeof(SysWakeupReason))]
[JsonSerializable(typeof(WiFiStatus))]
internal partial class ShellyRpcJsonSerializerContext : JsonSerializerContext;
