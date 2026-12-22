using ShellyRpc.Components.Kvs;

namespace ShellyRpc.Tests.Models;

public class KvsGetResultTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		KvsGetResult item = Fixture.Deserialize(
			Fixture.Documentation,
			"KVS.Get",
			ShellyRpcJsonSerializerContext.Default.KvsGetResult
		);

		Assert.Equal("08UD6EJ+gr/TQr/qou+aYFng==", item.Etag);
		Assert.Equal("value1", item.Value?.GetValue<string>());
	}
}
