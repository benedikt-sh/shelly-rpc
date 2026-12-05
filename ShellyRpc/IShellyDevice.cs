using ShellyRpc.Components.Shelly;
using ShellyRpc.Components.Switch;

namespace ShellyRpc;

public interface IShellyDevice
{
	IShellyClient Shelly { get; }

	ISwitchClient Switch { get; }
}
