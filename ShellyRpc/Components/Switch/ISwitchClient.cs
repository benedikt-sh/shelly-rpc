namespace ShellyRpc.Components.Switch;

public interface ISwitchClient
{
	/// <summary>
	///		Implements the Switch.GetStatus API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Switch/#switchgetstatus
	/// </summary>
	/// <param name="switchComponentInstanceId">The id of the Switch component instance.</param>
	///  <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="SwitchStatus"/> encoded switch status.</returns>
	Task<SwitchStatus> GetSwitchStatusAsync(
		int switchComponentInstanceId = 0,
		CancellationToken cancellationToken = default
	);

	///  <summary>
	/// 		Implements the Switch.GetSwitchConfig API of the Shelly-RPC-API.
	///
	/// 		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Switch/#switchgetconfig
	///  </summary>
	///  <param name="switchComponentInstanceId">The id of the Switch component instance.</param>
	///  <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	///  <returns>The <see cref="SwitchConfig"/> encoded switch config.</returns>
	Task<SwitchConfig> GetSwitchConfigAsync(
		int switchComponentInstanceId = 0,
		CancellationToken cancellationToken = default
	);
}
