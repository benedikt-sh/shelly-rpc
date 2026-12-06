using System.Text.Json.Serialization;
using ShellyRpc.Components.Shelly;
using ShellyRpc.Components.Switch;

namespace ShellyRpc;

[JsonSerializable(typeof(SwitchStatus))]
[JsonSerializable(typeof(SwitchStatusTemperature))]
[JsonSerializable(typeof(SwitchStatusEnergy))]
[JsonSerializable(typeof(SwitchStatusCounts))]
[JsonSerializable(typeof(SwitchConfig))]
[JsonSerializable(typeof(SwitchConfigCounts))]
[JsonSerializable(typeof(DeviceInfo))]
internal partial class ShellyRpcJsonSerializerContext : JsonSerializerContext;
