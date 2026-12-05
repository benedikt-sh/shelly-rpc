namespace ShellyRpc;

public interface IShellyClientFactory
{
	IShellyDevice Create(ShellyDeviceConfiguration deviceConfiguration);
}
