using ShellyRpc.Components.Http;

namespace ShellyRpc.Tests.Models;

public class HttpResultTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		HttpResult result = Fixture.Deserialize(
			Fixture.Documentation,
			"HTTP.POST",
			ShellyRpcJsonSerializerContext.Default.HttpResult
		);

		Assert.Equal(200, result.Code);
		Assert.Equal("OK", result.Message);
		Assert.Equal("application/json", result.Headers["Content-Type"]);
		Assert.Equal("{\"restart_required\":false}\r\n", result.Body);
		Assert.Null(result.BinaryBody);
	}
}
