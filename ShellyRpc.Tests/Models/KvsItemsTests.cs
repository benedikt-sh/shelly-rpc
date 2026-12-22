using ShellyRpc.Components.Kvs;

namespace ShellyRpc.Tests.Models;

public class KvsItemsTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		KvsItems items = Fixture.Deserialize(
			Fixture.Documentation,
			"KVS.GetMany",
			ShellyRpcJsonSerializerContext.Default.KvsItems
		);

		Assert.Equal(2, items.Items.Length);
		Assert.Equal("item2", items.Items[1].Key);
		Assert.Equal("08+jWymZ24aYJvhgIHUpLP0g==", items.Items[1].Etag);
		Assert.Equal("value2", items.Items[1].Value?.GetValue<string>());
		Assert.Equal(0, items.Offset);
		Assert.Equal(2, items.Total);
	}
}
