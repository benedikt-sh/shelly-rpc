using System.Text.Json;

namespace ShellyRpc.Components.Schedule;

internal sealed class ScheduleClient(RpcHttpClient httpClient)
	: IScheduleClient
{
	private const string ListSchedulesRoute = "/rpc/Schedule.List";

	private const string CreateScheduleRoute = "/rpc/Schedule.Create";

	private const string UpdateScheduleRoute = "/rpc/Schedule.Update";

	private const string DeleteScheduleRoute = "/rpc/Schedule.Delete";

	private const string DeleteAllSchedulesRoute = "/rpc/Schedule.DeleteAll";

	private const string EvalScheduleRoute = "/rpc/Schedule.Eval?timespec={0}{1}";

	/// <inheritdoc />
	public async Task<ScheduleList> ListSchedulesAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				ListSchedulesRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.ScheduleList
			)
			?? throw new DeserializationException(ListSchedulesRoute);
	}

	/// <inheritdoc />
	public async Task<ScheduleCreateResult> CreateScheduleAsync(
		string timespec,
		ScheduleCall[] calls,
		bool enabled = true,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				CreateScheduleRoute,
				new ScheduleCreateParameters
				{
					Timespec = timespec,
					Calls    = calls,
					Enabled  = enabled,
				},
				ShellyRpcJsonSerializerContext.Default.ScheduleCreateParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.ScheduleCreateResult
			)
			?? throw new DeserializationException(CreateScheduleRoute);
	}

	/// <inheritdoc />
	public async Task<ScheduleChangeResult> UpdateScheduleAsync(
		int jobId,
		Optional<string> timespec = default,
		Optional<ScheduleCall[]> calls = default,
		Optional<bool> enabled = default,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				UpdateScheduleRoute,
				new ScheduleUpdateParameters
				{
					Id       = jobId,
					Timespec = timespec,
					Calls    = calls,
					Enabled  = enabled,
				},
				ShellyRpcJsonSerializerContext.Default.ScheduleUpdateParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.ScheduleChangeResult
			)
			?? throw new DeserializationException(UpdateScheduleRoute);
	}

	/// <inheritdoc />
	public async Task<ScheduleChangeResult> DeleteScheduleAsync(
		int jobId,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				DeleteScheduleRoute,
				new ScheduleDeleteParameters
				{
					Id = jobId,
				},
				ShellyRpcJsonSerializerContext.Default.ScheduleDeleteParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.ScheduleChangeResult
			)
			?? throw new DeserializationException(DeleteScheduleRoute);
	}

	/// <inheritdoc />
	public async Task<ScheduleChangeResult> DeleteAllSchedulesAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				DeleteAllSchedulesRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.ScheduleChangeResult
			)
			?? throw new DeserializationException(DeleteAllSchedulesRoute);
	}

	/// <inheritdoc />
	public async Task<ScheduleEvalResult> EvalScheduleAsync(
		string timespec,
		long? now = null,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				EvalScheduleRoute
					.Replace("{0}", RpcHttpClient.ToQueryValue(timespec, ShellyRpcJsonSerializerContext.Default.String))
					.Replace("{1}", now == null ? string.Empty : $"&now={now}"),
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.ScheduleEvalResult
			)
			?? throw new DeserializationException(EvalScheduleRoute);
	}
}
