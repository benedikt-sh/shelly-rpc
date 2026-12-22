using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Schedule;

internal sealed class ScheduleCreateParameters
{
	[JsonPropertyName("timespec")]
	public string Timespec { get; set; } = string.Empty;

	[JsonPropertyName("calls")]
	public ScheduleCall[] Calls { get; set; } = [];

	[JsonPropertyName("enable")]
	public bool Enabled { get; set; }
}
