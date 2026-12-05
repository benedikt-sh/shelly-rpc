namespace ShellyRpc;

public class ShellyDeviceConfiguration
{
	public string BaseUrl { get; set; } = string.Empty;

	public TimeSpan? RequestTimeout { get; set; }

	public string? Username { get; set; }

	public string? Password { get; set; }
}
