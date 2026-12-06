namespace ShellyRpc.Components.Sys;

public interface ISysClient
{
	/// <summary>
	///		Implements the Sys.GetStatus API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Sys#sysgetstatus
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="SysStatus"/> encoded system status.</returns>
	Task<SysStatus> GetSysStatusAsync(CancellationToken cancellationToken = default);
}
