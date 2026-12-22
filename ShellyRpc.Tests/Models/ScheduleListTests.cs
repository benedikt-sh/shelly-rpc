using ShellyRpc.Components.Schedule;

namespace ShellyRpc.Tests.Models;

public class ScheduleListTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		ScheduleList list = Fixture.Deserialize(
			Fixture.Documentation,
			"Schedule.List",
			ShellyRpcJsonSerializerContext.Default.ScheduleList
		);

		Assert.Equal(4, list.Revision);
		Assert.Equal(2, list.Jobs.Length);
		Assert.Equal(1, list.Jobs[0].Id);
		Assert.True(list.Jobs[0].Enabled);
		Assert.Equal("0 0 8 * * SUN,MON,TUE,WED,THU,FRI,SAT", list.Jobs[0].Timespec);

		ScheduleCall call = Assert.Single(list.Jobs[0].Calls);

		Assert.Equal("Switch.Set", call.Method);
		Assert.False(call.Parameters?["on"]?.GetValue<bool>());
	}
}
