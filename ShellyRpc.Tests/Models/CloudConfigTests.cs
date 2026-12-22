using ShellyRpc.Components.Cloud;

namespace ShellyRpc.Tests.Models;

public class CloudConfigTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		CloudConfig config = Fixture.Deserialize(
			Fixture.Documentation,
			"Cloud.GetConfig",
			ShellyRpcJsonSerializerContext.Default.CloudConfig
		);

		Assert.False(config.Enabled);
		Assert.Equal("iot.shelly.cloud:6012/jrpc", config.Server);
	}
}
