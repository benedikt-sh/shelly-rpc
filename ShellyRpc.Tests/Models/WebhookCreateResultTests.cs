using ShellyRpc.Components.Webhook;

namespace ShellyRpc.Tests.Models;

public class WebhookCreateResultTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		WebhookCreateResult result = Fixture.Deserialize(
			Fixture.Documentation,
			"Webhook.Create",
			ShellyRpcJsonSerializerContext.Default.WebhookCreateResult
		);

		Assert.Equal(3, result.Id);
		Assert.Equal(1, result.Revision);
	}
}
