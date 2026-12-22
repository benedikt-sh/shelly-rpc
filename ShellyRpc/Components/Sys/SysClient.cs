using System.Text.Json;

namespace ShellyRpc.Components.Sys;

internal sealed class SysClient(RpcHttpClient httpClient)
	: ISysClient
{
	private const string GetSysStatusRoute = "/rpc/Sys.GetStatus";

	/// <inheritdoc />
	public async Task<SysStatus> GetSysStatusAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetSysStatusRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.SysStatus
			)
			?? throw new DeserializationException(GetSysStatusRoute);
	}
}
