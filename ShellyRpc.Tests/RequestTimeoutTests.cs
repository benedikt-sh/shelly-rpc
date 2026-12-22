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
}
