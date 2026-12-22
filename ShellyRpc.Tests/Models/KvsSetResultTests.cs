using ShellyRpc.Components.Kvs;

namespace ShellyRpc.Tests.Models;

public class KvsSetResultTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		KvsSetResult result = Fixture.Deserialize(
			Fixture.Documentation,
			"KVS.Set",
			ShellyRpcJsonSerializerContext.Default.KvsSetResult
		);

		Assert.Equal("08UD6EJ+gr/TQr/qou+aYFng==", result.Etag);
		Assert.Equal(1, result.Revision);
	}
}
