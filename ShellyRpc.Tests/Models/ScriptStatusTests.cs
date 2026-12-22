using ShellyRpc.Components.Script;

namespace ShellyRpc.Tests.Models;

public class ScriptStatusTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		ScriptStatus status = Fixture.Deserialize(
			Fixture.Documentation,
			"Script.GetStatus",
			ShellyRpcJsonSerializerContext.Default.ScriptStatus
		);

		Assert.Equal(1, status.Id);
		Assert.False(status.Running);
		Assert.Null(status.MemoryUsed);
		Assert.Empty(status.Errors);
	}
}
