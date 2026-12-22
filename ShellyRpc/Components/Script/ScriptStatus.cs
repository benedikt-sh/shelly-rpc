using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Script;

/// <summary>
///		Status of a script, as returned by Script.GetStatus.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Script#status
/// </summary>
public class ScriptStatus
{
	/// <summary>
	///		Id of the script.
	/// </summary>
	[JsonPropertyName("id")]
	public int Id { get; set; }

	/// <summary>
	///		<c>true</c> if the script is running, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("running")]
	public bool Running { get; set; }

	/// <summary>
	///		Memory in bytes used by the script. Only reported while the script is running.
	/// </summary>
	[JsonPropertyName("mem_used")]
	public long? MemoryUsed { get; set; }

	/// <summary>
	///		Peak memory in bytes used by the script since it was started. Only reported while the script is running.
	/// </summary>
	[JsonPropertyName("mem_peak")]
	public long? MemoryPeak { get; set; }

	/// <summary>
	///		Memory in bytes available for all scripts. Only reported while the script is running.
	/// </summary>
	[JsonPropertyName("mem_free")]
	public long? MemoryFree { get; set; }

	/// <summary>
	///		Share of the time spent in the script, updated every 10 seconds. Available since firmware 1.7.0.
	/// </summary>
	[JsonPropertyName("cpu")]
	public double? Cpu { get; set; }

	/// <summary>
	///		Errors of the last execution, for example <c>crashed</c>, <c>syntax_error</c> or <c>out_of_memory</c>. Empty
	///		if there is no error.
	/// </summary>
	[JsonPropertyName("errors")]
	public string[] Errors { get; set; } = [];
}
