namespace ShellyRpc.Components.Matter;

public interface IMatterClient
{
	/// <summary>
	///		Implements the Matter.GetStatus API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Matter#mattergetstatus
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="MatterStatus"/> encoded Matter status.</returns>
	Task<MatterStatus> GetMatterStatusAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the Matter.GetConfig API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Matter#mattergetconfig
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="MatterConfig"/> encoded Matter config.</returns>
	Task<MatterConfig> GetMatterConfigAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the Matter.SetConfig API of the Shelly-RPC-API.
	///
	///		Fields that are not set keep their value.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Matter#mattersetconfig
	/// </summary>
	/// <param name="config">The configuration fields to change.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="SetConfigResult"/> encoded result of the configuration change.</returns>
	Task<SetConfigResult> SetMatterConfigAsync(
		MatterConfigUpdate config,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Matter.GetSetupCode API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Matter#mattergetsetupcode
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="MatterSetupCode"/> encoded setup codes.</returns>
	Task<MatterSetupCode> GetSetupCodeAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the Matter.FactoryReset API of the Shelly-RPC-API.
	///
	///		Removes the device from all Matter fabrics, deletes all Matter data and restarts the device.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Matter#matterfactoryreset
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	Task FactoryResetAsync(CancellationToken cancellationToken = default);
}
