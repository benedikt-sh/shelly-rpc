using ShellyRpc.Components;
using ShellyRpc.Components.Switch;

namespace ShellyRpc.Tests.Clients;

public class SwitchClientTests
{
	[Fact]
	public async Task SetSwitchConfigAsync_SendsOnlyFieldsThatAreSet()
	{
		var stub = new StubDevice(Fixture.Read(Fixture.Documentation, "Switch.SetConfig"));

		SetConfigResult result = await stub
			.Create()
			.Switch
			.SetSwitchConfigAsync(
				new SwitchConfigUpdate
				{
					Name       = "Küche",
					AutoOff    = false,
					PowerLimit = null,
					Counts = new SwitchConfigCountsUpdate
					{
						PowerThreshold = 50,
					},
				},
				cancellationToken: TestContext.Current.CancellationToken
			);

		Assert.False(result.RestartRequired);
		Assert.Equal("POST /rpc/Switch.SetConfig", stub.Request);
		Assert.Equal(
			"""{"config":{"name":"Küche","auto_off":false,"power_limit":null,"counts":{"power_thr":50}},"id":0}""",
			stub.Body
		);
	}

	[Fact]
	public async Task SetSwitchAsync_OmitsOptionalParameters_WhenTheyAreNotSpecified()
	{
		var stub = new StubDevice(Fixture.Read(Fixture.Documentation, "Switch.Set"));

		SwitchSetResult result = await stub
			.Create()
			.Switch
			.SetSwitchAsync(false, cancellationToken: TestContext.Current.CancellationToken);

		Assert.False(result.WasOn);
		Assert.Equal("POST /rpc/Switch.Set", stub.Request);
		Assert.Equal("""{"on":false,"id":0}""", stub.Body);
	}

	[Fact]
	public async Task SetSwitchAsync_SendsOptionalParameters_WhenTheyAreSpecified()
	{
		var stub = new StubDevice(Fixture.Read(Fixture.Documentation, "Switch.Set"));

		await stub
			.Create()
			.Switch
			.SetSwitchAsync(true, 1.5, "test", 1, TestContext.Current.CancellationToken);

		Assert.Equal("""{"on":true,"toggle_after":1.5,"tag":"test","id":1}""", stub.Body);
	}

	[Fact]
	public async Task ToggleSwitchAsync_ReturnsPreviousState()
	{
		var stub = new StubDevice(Fixture.Read(Fixture.Documentation, "Switch.Toggle"));

		SwitchSetResult result = await stub
			.Create()
			.Switch
			.ToggleSwitchAsync(cancellationToken: TestContext.Current.CancellationToken);

		Assert.False(result.WasOn);
		Assert.Equal("POST /rpc/Switch.Toggle", stub.Request);
		Assert.Equal("""{"id":0}""", stub.Body);
	}

	[Fact]
	public async Task SetAllSwitchesAsync_ReturnsNull_WhenAllSwitchesAcceptTheChange()
	{
		var stub = new StubDevice();

		SwitchSetAllResult? result = await stub
			.Create()
			.Switch
			.SetAllSwitchesAsync(true, 60, cancellationToken: TestContext.Current.CancellationToken);

		Assert.Null(result);
		Assert.Equal("POST /rpc/Switch.SetAll", stub.Request);
		Assert.Equal("""{"on":true,"toggle_after":60}""", stub.Body);
	}

	[Fact]
	public async Task SetAllSwitchesAsync_ReturnsErrors_WhenASwitchRejectsTheChange()
	{
		var stub = new StubDevice(Fixture.Read(Fixture.Documentation, "Switch.SetAll"));

		SwitchSetAllResult? result = await stub
			.Create()
			.Switch
			.SetAllSwitchesAsync(true, cancellationToken: TestContext.Current.CancellationToken);

		Assert.NotNull(result);
		Assert.Equal(4, result.Results.Length);
		Assert.Null(result.Results[0]);
		Assert.Equal(-109, result.Results[1]?.Code);
		Assert.Equal("Precondition failed: Overvoltage condition present!", result.Results[1]?.Message);
	}

	[Fact]
	public async Task ResetSwitchCountersAsync_ReturnsPreviousValues()
	{
		var stub = new StubDevice(Fixture.Read(Fixture.Documentation, "Switch.ResetCounters"));

		SwitchResetCountersResult result = await stub
			.Create()
			.Switch
			.ResetSwitchCountersAsync(
				[
					SwitchCounterType.ActiveEnergy,
					SwitchCounterType.ReturnedActiveEnergy,
					SwitchCounterType.OnTime,
					SwitchCounterType.SwitchOn,
					SwitchCounterType.OnAboveThreshold,
				],
				cancellationToken: TestContext.Current.CancellationToken
			);

		Assert.Equal(11.679, result.ActiveEnergy?.Total);
		Assert.Equal(5.817, result.ReturnedActiveEnergy?.Total);
		Assert.Equal(2100, result.OnTime?.Total);
		Assert.Equal(15, result.SwitchOn?.Total);
		Assert.Equal(1500, result.OnAboveThreshold?.Total);
		Assert.Equal("POST /rpc/Switch.ResetCounters", stub.Request);
		Assert.Equal("""{"type":["aenergy","ret_aenergy","on_time","switch_on","on_above_thr"],"id":0}""", stub.Body);
	}
}
