using ShellyRpc.Components.Schedule;

namespace ShellyRpc.Tests.Models;

public class ScheduleCreateResultTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		ScheduleCreateResult result = Fixture.Deserialize(
			Fixture.Documentation,
			"Schedule.Create",
			ShellyRpcJsonSerializerContext.Default.ScheduleCreateResult
		);

		Assert.Equal(3, result.Id);
		Assert.Equal(5, result.Revision);
	}
}
