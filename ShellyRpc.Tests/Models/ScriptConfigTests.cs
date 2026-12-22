using ShellyRpc.Components.Script;

namespace ShellyRpc.Tests.Models;

public class ScriptConfigTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		ScriptConfig config = Fixture.Deserialize(
			Fixture.Documentation,
			"Script.GetConfig",
			ShellyRpcJsonSerializerContext.Default.ScriptConfig
		);

		Assert.Equal(1, config.Id);
		Assert.Equal("scr_1", config.Name);
		Assert.False(config.Enabled);
	}
}
