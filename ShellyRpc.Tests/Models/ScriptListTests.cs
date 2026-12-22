using ShellyRpc.Components.Script;

namespace ShellyRpc.Tests.Models;

public class ScriptListTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		ScriptList list = Fixture.Deserialize(
			Fixture.Documentation,
			"Script.List",
			ShellyRpcJsonSerializerContext.Default.ScriptList
		);

		Assert.Equal(2, list.Scripts.Length);
		Assert.Equal(1, list.Scripts[0].Id);
		Assert.Equal("my_script", list.Scripts[0].Name);
		Assert.False(list.Scripts[0].Enabled);
		Assert.True(list.Scripts[0].Running);
	}
}
