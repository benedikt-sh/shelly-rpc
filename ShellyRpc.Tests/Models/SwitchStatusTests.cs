using ShellyRpc.Components.Switch;

namespace ShellyRpc.Tests.Models;

public class SwitchStatusTests
{
	[Theory]
	[InlineData(Fixture.PlusPlugS, true, 26.4, 236.1, 0.142, 32.9)]
	[InlineData(Fixture.PlugSG3, true, 0.0, 235.8, 0.0, 40.3)]
	public void Deserialize_ReadsMeasurements(
		string device,
		bool output,
		double power,
		double voltage,
		double current,
		double celsius
	)
	{
		SwitchStatus status = Load(device);

		Assert.Equal(output, status.Output);
		Assert.Equal(power, status.Power);
		Assert.Equal(voltage, status.Voltage);
		Assert.Equal(current, status.Current);
		Assert.Equal(celsius, status.Temperature?.Celsius);
	}

	[Theory]
	[InlineData(Fixture.PlusPlugS, 236912.914, 1796251560L)]
	[InlineData(Fixture.PlugSG3, 263.391, 1796251500L)]
	public void Deserialize_ReadsActiveEnergy(string device, double total, long minuteTimestamp)
	{
		SwitchStatus status = Load(device);

		Assert.NotNull(status.ActiveEnergy);
		Assert.Equal(total, status.ActiveEnergy.Total);
		Assert.Equal(minuteTimestamp, status.ActiveEnergy.MinuteTimestamp);
		Assert.Equal(3, status.ActiveEnergy.ByMinute?.Length);
	}

	[Fact]
	public void Deserialize_ReadsGen3OnlyFields()
	{
		SwitchStatus status = Load(Fixture.PlugSG3);

		Assert.Equal(49.9, status.Frequency);
		Assert.Equal(0.0, status.ReturnedActiveEnergy?.Total);
		Assert.NotNull(status.Counts);
		Assert.Equal(80340, status.Counts.OnTime);
		Assert.Equal(3, status.Counts.SwitchOn);
		Assert.Equal(30, status.Counts.OnAboveThreshold);
	}

	[Fact]
	public void Deserialize_OptionalFieldsAreNull_WhenDeviceDoesNotReportThem()
	{
		SwitchStatus status = Load(Fixture.PlusPlugS);

		Assert.Null(status.Frequency);
		Assert.Null(status.PowerFactor);
		Assert.Null(status.ReturnedActiveEnergy);
		Assert.Null(status.Counts);
		Assert.Null(status.Tag);
		Assert.Null(status.TimerType);
		Assert.Empty(status.Errors);
	}

	private static SwitchStatus Load(string device)
	{
		return Fixture.Deserialize(device, "Switch.GetStatus", ShellyRpcJsonSerializerContext.Default.SwitchStatus);
	}
}
