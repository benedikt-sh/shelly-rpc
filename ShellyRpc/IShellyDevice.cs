using ShellyRpc.Components.Shelly;
using ShellyRpc.Components.Switch;
using ShellyRpc.Components.Sys;
using ShellyRpc.Components.WiFi;

namespace ShellyRpc;

public interface IShellyDevice
{
	IShellyClient Shelly { get; }

	ISwitchClient Switch { get; }

	ISysClient Sys { get; }

	IWiFiClient WiFi { get; }
}
