namespace ShellyRpc;

/// <summary>
///		Creates <see cref="IShellyDevice"/> instances for Shelly Gen2+ devices.
/// </summary>
public interface IShellyClientFactory
{
	/// <summary>
	///		Creates a device client for the given configuration. If a password is set, its credentials are used to
	///		answer the digest authentication challenges of the device.
	/// </summary>
	/// <param name="deviceConfiguration">Address, credentials and request timeout of the device.</param>
	/// <returns>The <see cref="IShellyDevice"/> to call the RPC methods of the device.</returns>
	IShellyDevice Create(ShellyDeviceConfiguration deviceConfiguration);
}
