using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Schedule;

internal sealed class ScheduleDeleteParameters
{
	[JsonPropertyName("id")]
	public int Id { get; set; }
}
