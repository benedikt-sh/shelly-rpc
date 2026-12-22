namespace ShellyRpc.Components.Cloud;

public interface ICloudClient
{
	/// <summary>
	///		Implements the Cloud.GetStatus API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Cloud#cloudgetstatus
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="CloudStatus"/> encoded cloud status.</returns>
	Task<CloudStatus> GetCloudStatusAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the Cloud.GetConfig API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Cloud#cloudgetconfig
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="CloudConfig"/> encoded cloud config.</returns>
	Task<CloudConfig> GetCloudConfigAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the Cloud.SetConfig API of the Shelly-RPC-API.
	///
	///		Fields that are not set keep their value.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Cloud#cloudsetconfig
	/// </summary>
	/// <param name="config">The configuration fields to change.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="SetConfigResult"/> encoded result of the configuration change.</returns>
	Task<SetConfigResult> SetCloudConfigAsync(
		CloudConfigUpdate config,
		CancellationToken cancellationToken = default
	);
}
