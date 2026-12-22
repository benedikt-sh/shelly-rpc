namespace ShellyRpc.Tests;

public class RequestTimeoutTests
{
	[Fact]
	public async Task Request_ThrowsLikeHttpClient_WhenRequestTimeoutElapses()
	{
		IShellyDevice device = new StubDevice(responseDelay: Timeout.InfiniteTimeSpan)
			.Create(TimeSpan.FromMilliseconds(50));

		TaskCanceledException exception = await Assert.ThrowsAsync<TaskCanceledException>(() =>
			device.Sys.GetSysStatusAsync(TestContext.Current.CancellationToken)
		);

		Assert.IsType<TimeoutException>(exception.InnerException);
	}

	[Fact]
	public async Task Request_IsNotReportedAsTimeout_WhenCallerCancels()
	{
		using var cancellation = new CancellationTokenSource(TimeSpan.FromMilliseconds(50));

		IShellyDevice device = new StubDevice(responseDelay: Timeout.InfiniteTimeSpan)
			.Create(TimeSpan.FromMinutes(1));

		TaskCanceledException exception = await Assert.ThrowsAsync<TaskCanceledException>(() =>
			device.Sys.GetSysStatusAsync(cancellation.Token)
		);

		Assert.IsNotType<TimeoutException>(exception.InnerException);
	}

	[Theory]
	[InlineData(0)]
	[InlineData(-1)]
	public void Create_Throws_WhenRequestTimeoutIsNotPositive(int seconds)
	{
		using var factory = new ShellyClientFactory();

		Assert.Throws<ArgumentOutOfRangeException>(() =>
			factory.Create(CreateConfiguration(TimeSpan.FromSeconds(seconds)))
		);
	}

	[Fact]
	public void Create_AcceptsInfiniteRequestTimeout()
	{
		using var factory = new ShellyClientFactory();

		Assert.NotNull(factory.Create(CreateConfiguration(Timeout.InfiniteTimeSpan)));
	}

	private static ShellyDeviceConfiguration CreateConfiguration(TimeSpan requestTimeout)
	{
		return new ShellyDeviceConfiguration
		{
			BaseUrl        = "http://192.168.1.10",
			RequestTimeout = requestTimeout,
		};
	}
}
