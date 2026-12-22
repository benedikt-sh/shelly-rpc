using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		State of the default configuration that is applied after a factory reset.
/// </summary>
public class SysDefaultConfig
{
	/// <summary>
	///		<c>true</c> if a default configuration is installed, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("exists")]
	public bool Exists { get; set; }

	/// <summary>
	///		Unix timestamp (UTC) of the creation of the default configuration. Only reported if one is installed.
	/// </summary>
	[JsonPropertyName("created")]
	public long? Created { get; set; }

	/// <summary>
	///		Reason why the last creation of a default configuration failed. Only reported if it failed.
	/// </summary>
	[JsonPropertyName("error")]
	public string? Error { get; set; }

	/// <summary>
	///		Maximum size of a default configuration in bytes.
	/// </summary>
	[JsonPropertyName("max_size")]
	public long? MaxSize { get; set; }
}
