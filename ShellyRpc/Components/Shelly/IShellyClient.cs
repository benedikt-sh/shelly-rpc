namespace ShellyRpc.Components.Shelly;

public interface IShellyClient
{
	/// <summary>
	///		Implements the Shelly.GetDeviceInfo API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellygetdeviceinfo
	/// </summary>
	/// <param name="includeExtraIdentifyingInformation">The flag specifying if extra identifying information should be displayed. Optional</param>
	///  <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="DeviceInfo"/> encoded device information.</returns>
	Task<DeviceInfo> GetDeviceInfoAsync(
		bool includeExtraIdentifyingInformation = false,
		CancellationToken cancellationToken = default
	);
}
