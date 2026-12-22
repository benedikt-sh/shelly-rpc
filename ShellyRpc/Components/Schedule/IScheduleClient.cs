namespace ShellyRpc.Components.Schedule;

public interface IScheduleClient
{
	/// <summary>
	///		Implements the Schedule.List API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Schedule#schedulelist
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="ScheduleList"/> encoded schedule jobs of the device.</returns>
	Task<ScheduleList> ListSchedulesAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the Schedule.Create API of the Shelly-RPC-API.
	///
	///		A device supports up to 20 schedule jobs.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Schedule#schedulecreate
	/// </summary>
	/// <param name="timespec">The cron expression in the format <c>second minute hour day-of-month month day-of-week</c>, or an expression like <c>@sunset-1h</c>.</param>
	/// <param name="calls">The methods to call, up to 5.</param>
	/// <param name="enabled"><c>true</c> to enable the schedule job, <c>false</c> otherwise.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="ScheduleCreateResult"/> encoded id of the created schedule job.</returns>
	Task<ScheduleCreateResult> CreateScheduleAsync(
		string timespec,
		ScheduleCall[] calls,
		bool enabled = true,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Schedule.Update API of the Shelly-RPC-API.
	///
	///		Parameters that are not specified keep their value.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Schedule#scheduleupdate
	/// </summary>
	/// <param name="jobId">The id of the schedule job.</param>
	/// <param name="timespec">The cron expression in the format <c>second minute hour day-of-month month day-of-week</c>, or an expression like <c>@sunset-1h</c>.</param>
	/// <param name="calls">The methods to call, up to 5.</param>
	/// <param name="enabled"><c>true</c> to enable the schedule job, <c>false</c> otherwise.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="ScheduleChangeResult"/> encoded result of the change.</returns>
	Task<ScheduleChangeResult> UpdateScheduleAsync(
		int jobId,
		Optional<string> timespec = default,
		Optional<ScheduleCall[]> calls = default,
		Optional<bool> enabled = default,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Schedule.Delete API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Schedule#scheduledelete
	/// </summary>
	/// <param name="jobId">The id of the schedule job.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="ScheduleChangeResult"/> encoded result of the change.</returns>
	Task<ScheduleChangeResult> DeleteScheduleAsync(
		int jobId,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Schedule.DeleteAll API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Schedule#scheduledeleteall
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="ScheduleChangeResult"/> encoded result of the change.</returns>
	Task<ScheduleChangeResult> DeleteAllSchedulesAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the Schedule.Eval API of the Shelly-RPC-API.
	///
	///		Returns the previous and the next execution time of a cron expression.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Schedule#scheduleeval
	/// </summary>
	/// <param name="timespec">The cron expression in the format <c>second minute hour day-of-month month day-of-week</c>, or an expression like <c>@sunset-1h</c>.</param>
	/// <param name="now">The Unix timestamp (UTC) to use as current time. Defaults to the time of the device. Optional</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="ScheduleEvalResult"/> encoded execution times.</returns>
	Task<ScheduleEvalResult> EvalScheduleAsync(
		string timespec,
		long? now = null,
		CancellationToken cancellationToken = default
	);
}
