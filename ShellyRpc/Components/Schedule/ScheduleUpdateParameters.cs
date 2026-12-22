using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Schedule;

internal sealed class ScheduleUpdateParameters
{
	[JsonPropertyName("id")]
	public int Id { get; set; }

	[JsonPropertyName("timespec")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string> Timespec { get; set; }

	[JsonPropertyName("calls")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<ScheduleCall[]> Calls { get; set; }

	[JsonPropertyName("enable")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> Enabled { get; set; }
}
