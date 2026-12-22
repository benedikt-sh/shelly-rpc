namespace ShellyRpc.Components.Script;

public interface IScriptClient
{
	/// <summary>
	///		Implements the Script.GetStatus API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Script#scriptgetstatus
	/// </summary>
	/// <param name="scriptId">The id of the script.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="ScriptStatus"/> encoded script status.</returns>
	Task<ScriptStatus> GetScriptStatusAsync(
		int scriptId,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Script.GetConfig API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Script#scriptgetconfig
	/// </summary>
	/// <param name="scriptId">The id of the script.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="ScriptConfig"/> encoded script config.</returns>
	Task<ScriptConfig> GetScriptConfigAsync(
		int scriptId,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Script.SetConfig API of the Shelly-RPC-API.
	///
	///		Fields that are not set keep their value.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Script#scriptsetconfig
	/// </summary>
	/// <param name="scriptId">The id of the script.</param>
	/// <param name="config">The configuration fields to change.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="SetConfigResult"/> encoded result of the configuration change.</returns>
	Task<SetConfigResult> SetScriptConfigAsync(
		int scriptId,
		ScriptConfigUpdate config,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Script.List API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Script#scriptlist
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="ScriptList"/> encoded scripts of the device.</returns>
	Task<ScriptList> ListScriptsAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the Script.Create API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Script#scriptcreate
	/// </summary>
	/// <param name="name">The name of the script. The device assigns a default name if not specified. Optional</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="ScriptCreateResult"/> encoded id of the created script.</returns>
	Task<ScriptCreateResult> CreateScriptAsync(
		string? name = null,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Script.Delete API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Script#scriptdelete
	/// </summary>
	/// <param name="scriptId">The id of the script.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	Task DeleteScriptAsync(
		int scriptId,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Script.Start API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Script#scriptstart
	/// </summary>
	/// <param name="scriptId">The id of the script.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="ScriptStateChangeResult"/> encoded previous state of the script.</returns>
	Task<ScriptStateChangeResult> StartScriptAsync(
		int scriptId,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Script.Stop API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Script#scriptstop
	/// </summary>
	/// <param name="scriptId">The id of the script.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="ScriptStateChangeResult"/> encoded previous state of the script.</returns>
	Task<ScriptStateChangeResult> StopScriptAsync(
		int scriptId,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Script.PutCode API of the Shelly-RPC-API.
	///
	///		The script must not be running. Long code has to be uploaded in chunks.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Script#scriptputcode
	/// </summary>
	/// <param name="scriptId">The id of the script.</param>
	/// <param name="code">The code to upload.</param>
	/// <param name="append"><c>true</c> to append the code to the existing code, <c>false</c> to replace it.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="ScriptPutCodeResult"/> encoded length of the uploaded code.</returns>
	Task<ScriptPutCodeResult> PutCodeAsync(
		int scriptId,
		string code,
		bool append = false,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Script.GetCode API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Script#scriptgetcode
	/// </summary>
	/// <param name="scriptId">The id of the script.</param>
	/// <param name="offset">The offset of the chunk in bytes.</param>
	/// <param name="length">The maximum number of bytes to read. Optional</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="ScriptCode"/> encoded chunk of the code.</returns>
	Task<ScriptCode> GetCodeAsync(
		int scriptId,
		int offset = 0,
		int? length = null,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Script.Eval API of the Shelly-RPC-API.
	///
	///		The script has to be running.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Script#scripteval
	/// </summary>
	/// <param name="scriptId">The id of the script.</param>
	/// <param name="code">The code to evaluate in the script.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="ScriptEvalResult"/> encoded result of the code.</returns>
	Task<ScriptEvalResult> EvalAsync(
		int scriptId,
		string code,
		CancellationToken cancellationToken = default
	);
}
