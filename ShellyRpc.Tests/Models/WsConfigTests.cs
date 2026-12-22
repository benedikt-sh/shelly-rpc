using ShellyRpc.Components.Ws;

namespace ShellyRpc.Tests.Models;

public class WsConfigTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		WsConfig config = Fixture.Deserialize(
			Fixture.Documentation,
			"Ws.GetConfig",
			ShellyRpcJsonSerializerContext.Default.WsConfig
		);

		Assert.False(config.Enabled);
		Assert.Null(config.Server);
		Assert.Equal("*", config.SslCa);
	}
}
