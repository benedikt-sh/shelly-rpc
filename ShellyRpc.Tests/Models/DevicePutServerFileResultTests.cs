using ShellyRpc.Components.Shelly;

namespace ShellyRpc.Tests.Models;

public class DevicePutServerFileResultTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		DevicePutServerFileResult result = Load("Shelly.PutHTTPServerCABundle");

		Assert.Equal(753, result.Length);
		Assert.True(result.RestartRequired);
	}

	[Fact]
	public void Deserialize_LeavesLengthNull_WhenItIsNotReported()
	{
		DevicePutServerFileResult result = Load("Shelly.PutHTTPServerCert");

		Assert.Null(result.Length);
		Assert.True(result.RestartRequired);
	}

	private static DevicePutServerFileResult Load(string method)
	{
		return Fixture.Deserialize(
			Fixture.Documentation,
			method,
			ShellyRpcJsonSerializerContext.Default.DevicePutServerFileResult
		);
	}
}
