using ShellyRpc.Components.Ws;

namespace ShellyRpc.Tests.Models;

public class WsStatusTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		WsStatus status = Fixture.Deserialize(
			Fixture.Documentation,
			"Ws.GetStatus",
			ShellyRpcJsonSerializerContext.Default.WsStatus
		);

		Assert.False(status.Connected);
	}
}
