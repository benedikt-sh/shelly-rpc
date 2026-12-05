using System.Text.Json.Serialization;
using ShellyRpc.Components.Shelly;
using ShellyRpc.Components.Switch;

namespace ShellyRpc;

[JsonSerializable(typeof(SwitchStatus))]
[JsonSerializable(typeof(SwitchStatusTemperature))]
[JsonSerializable(typeof(SwitchConfig))]
[JsonSerializable(typeof(DeviceInfo))]
internal partial class ShellyRpcJsonSerializerContext : JsonSerializerContext;
