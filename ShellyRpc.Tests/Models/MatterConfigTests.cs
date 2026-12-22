using ShellyRpc.Components.Matter;

namespace ShellyRpc.Tests.Models;

public class MatterConfigTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		MatterConfig config = Fixture.Deserialize(
			Fixture.Documentation,
			"Matter.GetConfig",
			ShellyRpcJsonSerializerContext.Default.MatterConfig
		);

		Assert.True(config.Enabled);
	}
}
