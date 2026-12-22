using ShellyRpc.Components.Schedule;
using System.Text.Json.Nodes;

namespace ShellyRpc.Tests.Clients;

public class ScheduleClientTests
{
	[Fact]
	public Task ListSchedulesAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Schedule.ListSchedulesAsync(cancellationToken),
			"GET /rpc/Schedule.List"
		);
	}

	[Fact]
	public Task CreateScheduleAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Schedule.CreateScheduleAsync(
					"0 0 22 * * FRI",
					[
						new ScheduleCall
						{
							Method = "Shelly.GetDeviceInfo",
						},
						new ScheduleCall
						{
							Method = "Switch.Set",
							Parameters = new JsonObject
							{
								["id"] = 0,
								["on"] = true,
							},
						},
					],
					cancellationToken: cancellationToken
				),
			"POST /rpc/Schedule.Create",
			"""{"timespec":"0 0 22 * * FRI","calls":[{"method":"Shelly.GetDeviceInfo"},{"method":"Switch.Set","params":{"id":0,"on":true}}],"enable":true}"""
		);
	}

	[Fact]
	public Task UpdateScheduleAsync_SendsOnlySpecifiedParameters()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Schedule.UpdateScheduleAsync(3, enabled: false, cancellationToken: cancellationToken),
			"POST /rpc/Schedule.Update",
			"""{"id":3,"enable":false}"""
		);
	}

	[Fact]
	public Task DeleteScheduleAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Schedule.DeleteScheduleAsync(3, cancellationToken),
			"POST /rpc/Schedule.Delete",
			"""{"id":3}"""
		);
	}

	[Fact]
	public Task DeleteAllSchedulesAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Schedule.DeleteAllSchedulesAsync(cancellationToken),
			"POST /rpc/Schedule.DeleteAll",
			"""{}"""
		);
	}

	[Fact]
	public Task EvalScheduleAsync_OmitsCurrentTime_WhenItIsNotSpecified()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Schedule.EvalScheduleAsync("@sunset-1h", cancellationToken: cancellationToken),
			"GET /rpc/Schedule.Eval?timespec=%22%40sunset-1h%22"
		);
	}

	[Fact]
	public Task EvalScheduleAsync_SendsCurrentTime_WhenItIsSpecified()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Schedule.EvalScheduleAsync("0 0 8 * * MON", 1704067200, cancellationToken),
			"GET /rpc/Schedule.Eval?timespec=%220%200%208%20%2A%20%2A%20MON%22&now=1704067200"
		);
	}
}
