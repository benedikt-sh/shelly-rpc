using ShellyRpc.Components.Script;

namespace ShellyRpc.Tests.Models;

public class ScriptCodeTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		ScriptCode code = Fixture.Deserialize(
			Fixture.Documentation,
			"Script.GetCode",
			ShellyRpcJsonSerializerContext.Default.ScriptCode
		);

		Assert.Equal("console.log(5+6)", code.Data);
		Assert.Equal(0, code.Left);
	}
}
