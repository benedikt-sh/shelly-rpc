using ShellyRpc.Components.Schedule;

namespace ShellyRpc.Tests.Models;

public class ScheduleEvalResultTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		ScheduleEvalResult result = Fixture.Deserialize(
			Fixture.Documentation,
			"Schedule.Eval",
			ShellyRpcJsonSerializerContext.Default.ScheduleEvalResult
		);

		Assert.Equal(1704067200, result.Now);
		Assert.Equal(1704153600, result.Next);
		Assert.Equal(1703836800, result.Previous);
	}
}
