using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Switch;

/// <summary>
///		Error of a Switch component instance that rejected a state change.
/// </summary>
public class SwitchSetAllError
{
	/// <summary>
	///		Code of the error.
	/// </summary>
	[JsonPropertyName("code")]
	public int Code { get; set; }

	/// <summary>
	///		Description of the error.
	/// </summary>
	[JsonPropertyName("message")]
	public string Message { get; set; } = string.Empty;
}
