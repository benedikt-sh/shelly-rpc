using ShellyRpc.Components.Shelly;
using ShellyRpc.Components.Switch;

namespace ShellyRpc;

internal sealed class ShellyDevice(HttpClient httpClient)
	: IShellyDevice
{
	public IShellyClient Shelly { get; } = new ShellyClient(httpClient);

	public ISwitchClient Switch { get; } = new SwitchClient(httpClient);
}
