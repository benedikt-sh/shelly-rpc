using ShellyRpc.Components.Cloud;

namespace ShellyRpc.Tests.Models;

public class CloudStatusTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		CloudStatus status = Fixture.Deserialize(
			Fixture.Documentation,
			"Cloud.GetStatus",
			ShellyRpcJsonSerializerContext.Default.CloudStatus
		);

		Assert.True(status.Connected);
	}
}
