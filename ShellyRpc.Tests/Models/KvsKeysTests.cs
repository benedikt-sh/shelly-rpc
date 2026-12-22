using ShellyRpc.Components.Kvs;

namespace ShellyRpc.Tests.Models;

public class KvsKeysTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		KvsKeys keys = Fixture.Deserialize(
			Fixture.Documentation,
			"KVS.List",
			ShellyRpcJsonSerializerContext.Default.KvsKeys
		);

		Assert.Equal(2, keys.Keys.Count);
		Assert.Equal("08UD6EJ+gr/TQr/qou+aYFng==", keys.Keys["item1"].Etag);
		Assert.Equal(3, keys.Revision);
	}
}
