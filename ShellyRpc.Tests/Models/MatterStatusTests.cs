using ShellyRpc.Components.Matter;

namespace ShellyRpc.Tests.Models;

public class MatterStatusTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		MatterStatus status = Fixture.Deserialize(
			Fixture.Documentation,
			"Matter.GetStatus",
			ShellyRpcJsonSerializerContext.Default.MatterStatus
		);

		Assert.Equal(0, status.FabricCount);
		Assert.True(status.Commissionable);
	}
}
