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

	/// <summary>
	///		Implements the Switch.SetConfig API of the Shelly-RPC-API.
	///
	///		Fields that are not set keep their value.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Switch#switchsetconfig
	/// </summary>
	/// <param name="config">The configuration fields to change.</param>
	/// <param name="switchComponentInstanceId">The id of the Switch component instance.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="SetConfigResult"/> encoded result of the configuration change.</returns>
	Task<SetConfigResult> SetSwitchConfigAsync(
		SwitchConfigUpdate config,
		int switchComponentInstanceId = 0,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Switch.Set API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Switch#switchset
	/// </summary>
	/// <param name="on"><c>true</c> to switch on, <c>false</c> to switch off.</param>
	/// <param name="toggleAfter">The seconds after which the switch flips back. Optional</param>
	/// <param name="tag">The origin of the state change, up to 20 characters. Optional</param>
	/// <param name="switchComponentInstanceId">The id of the Switch component instance.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="SwitchSetResult"/> encoded previous state of the switch.</returns>
	Task<SwitchSetResult> SetSwitchAsync(
		bool on,
		double? toggleAfter = null,
		string? tag = null,
		int switchComponentInstanceId = 0,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Switch.Toggle API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Switch#switchtoggle
	/// </summary>
	/// <param name="tag">The origin of the state change, up to 20 characters. Optional</param>
	/// <param name="switchComponentInstanceId">The id of the Switch component instance.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="SwitchSetResult"/> encoded previous state of the switch.</returns>
	Task<SwitchSetResult> ToggleSwitchAsync(
		string? tag = null,
		int switchComponentInstanceId = 0,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Switch.SetAll API of the Shelly-RPC-API.
	///
	///		Sets the output state of all Switch components of the device. Available since firmware 2.2.0.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Switch#switchsetall
	/// </summary>
	/// <param name="on"><c>true</c> to switch on, <c>false</c> to switch off.</param>
	/// <param name="toggleAfter">The seconds after which the switch flips back. Optional</param>
	/// <param name="tag">The origin of the state change, up to 20 characters. Optional</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="SwitchSetAllResult"/> encoded errors, <c>null</c> if all switches accepted the state change.</returns>
	Task<SwitchSetAllResult?> SetAllSwitchesAsync(
		bool on,
		double? toggleAfter = null,
		string? tag = null,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Switch.ResetCounters API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Switch#switchresetcounters
	/// </summary>
	/// <param name="types">The counters to reset: <c>aenergy</c>, <c>ret_aenergy</c>, <c>on_time</c>, <c>switch_on</c> or <c>on_above_thr</c>. Resets all counters if not specified. Optional</param>
	/// <param name="switchComponentInstanceId">The id of the Switch component instance.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="SwitchResetCountersResult"/> encoded values of the counters before the reset.</returns>
	Task<SwitchResetCountersResult> ResetSwitchCountersAsync(
		string[]? types = null,
		int switchComponentInstanceId = 0,
		CancellationToken cancellationToken = default
	);
}
