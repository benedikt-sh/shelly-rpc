using ShellyRpc.Components.Shelly;

namespace ShellyRpc.Tests.Models;

public class DevicePutFileResultTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		DevicePutFileResult result = Fixture.Deserialize(
			Fixture.Documentation,
			"Shelly.PutUserCA",
			ShellyRpcJsonSerializerContext.Default.DevicePutFileResult
		);

		Assert.Equal(64, result.Length);
	}
}
