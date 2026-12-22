using ShellyRpc.Components.Matter;

namespace ShellyRpc.Tests.Models;

public class MatterSetupCodeTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		MatterSetupCode setupCode = Fixture.Deserialize(
			Fixture.Documentation,
			"Matter.GetSetupCode",
			ShellyRpcJsonSerializerContext.Default.MatterSetupCode
		);

		Assert.Equal("MT:00000O-O03.3QG5.000", setupCode.QrCode);
		Assert.Equal("00576700759", setupCode.ManualCode);
	}
}
