using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Status of the device system, as returned by Sys.GetStatus.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Sys#status
/// </summary>
public class SysStatus
{
	/// <summary>
	///		MAC address of the device.
	/// </summary>
	[JsonPropertyName("mac")]
	public string Mac { get; set; } = string.Empty;

	/// <summary>
	///		<c>true</c> if a restart is required to apply a configuration change or deferred operation,
	///		<c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("restart_required")]
	public bool RestartRequired { get; set; }

	/// <summary>
	///		Local time in the format <c>HH:MM</c>, <c>null</c> if the time is not synced.
	/// </summary>
	[JsonPropertyName("time")]
	public string? Time { get; set; }

	/// <summary>
	///		Unix timestamp (UTC), <c>null</c> if the time is not synced.
	/// </summary>
	[JsonPropertyName("unixtime")]
	public long? UnixTime { get; set; }

	/// <summary>
	///		Unix timestamp (UTC) of the last time synchronization, <c>null</c> if the time is not synced.
	/// </summary>
	[JsonPropertyName("last_sync_ts")]
	public long? LastSyncTimestamp { get; set; }

	/// <summary>
	///		Seconds since the last reboot.
	/// </summary>
	[JsonPropertyName("uptime")]
	public long Uptime { get; set; }

	/// <summary>
	///		Total size of the RAM in bytes.
	/// </summary>
	[JsonPropertyName("ram_size")]
	public long RamSize { get; set; }

	/// <summary>
	///		Size of the free RAM in bytes.
	/// </summary>
	[JsonPropertyName("ram_free")]
	public long RamFree { get; set; }

	/// <summary>
	///		Not part of the documented response.
	/// </summary>
	[JsonPropertyName("ram_min_free")]
	public long? RamMinFree { get; set; }

	/// <summary>
	///		Total size of the file system in bytes.
	/// </summary>
	[JsonPropertyName("fs_size")]
	public long FsSize { get; set; }

	/// <summary>
	///		Size of the free file system in bytes.
	/// </summary>
	[JsonPropertyName("fs_free")]
	public long FsFree { get; set; }

	/// <summary>
	///		Configuration revision number.
	/// </summary>
	[JsonPropertyName("cfg_rev")]
	public int ConfigRevision { get; set; }

	/// <summary>
	///		KVS revision number.
	/// </summary>
	[JsonPropertyName("kvs_rev")]
	public int KvsRevision { get; set; }

	/// <summary>
	///		Schedules revision number. Only reported if schedules are enabled.
	/// </summary>
	[JsonPropertyName("schedule_rev")]
	public int? ScheduleRevision { get; set; }

	/// <summary>
	///		Webhooks revision number. Only reported if webhooks are enabled.
	/// </summary>
	[JsonPropertyName("webhook_rev")]
	public int? WebhookRevision { get; set; }

	/// <summary>
	///		KNX configuration revision number. Only reported by KNX devices with KNX enabled.
	/// </summary>
	[JsonPropertyName("knx_rev")]
	public int? KnxRevision { get; set; }

	/// <summary>
	///		BLE cloud relay configuration revision number. Not reported by every device.
	/// </summary>
	[JsonPropertyName("btrelay_rev")]
	public int? BtRelayRevision { get; set; }

	/// <summary>
	///		BTHomeControl configuration revision number. Not reported by every device.
	/// </summary>
	[JsonPropertyName("bthc_rev")]
	public int? BtHomeControlRevision { get; set; }

	/// <summary>
	///		Firmware updates available for the device. Refreshed every 24 hours.
	/// </summary>
	[JsonPropertyName("available_updates")]
	public SysAvailableUpdates AvailableUpdates { get; set; } = new SysAvailableUpdates();

	/// <summary>
	///		Reason of the last wakeup. Only reported by battery-operated devices.
	/// </summary>
	[JsonPropertyName("wakeup_reason")]
	public SysWakeupReason? WakeupReason { get; set; }

	/// <summary>
	///		Period in seconds at which a battery-operated device wakes up to keep alive.
	/// </summary>
	[JsonPropertyName("wakeup_period")]
	public int? WakeupPeriod { get; set; }

	/// <summary>
	///		Not part of the documented response.
	/// </summary>
	[JsonPropertyName("reset_reason")]
	public int? ResetReason { get; set; }

	/// <summary>
	///		State of the configuration backup. Only reported by devices that support backups. Available since
	///		firmware 2.2.0.
	/// </summary>
	[JsonPropertyName("backup")]
	public SysBackup? Backup { get; set; }

	/// <summary>
	///		State of the default configuration. Only reported by devices that support a default configuration.
	///		Available since firmware 2.2.0.
	/// </summary>
	[JsonPropertyName("default_config")]
	public SysDefaultConfig? DefaultConfig { get; set; }

	/// <summary>
	///		State of the provisioning. Only reported while the device is provisioned. Available since firmware 2.0.0.
	/// </summary>
	[JsonPropertyName("provisioning")]
	public SysProvisioning? Provisioning { get; set; }

	/// <summary>
	///		State of the scan for other Shelly devices. Only reported while a scan is running. Available since
	///		firmware 2.2.0.
	/// </summary>
	[JsonPropertyName("discovery")]
	public SysDiscovery? Discovery { get; set; }

	/// <summary>
	///		Offset of the local time to UTC in seconds.
	/// </summary>
	[JsonPropertyName("utc_offset")]
	public int UtcOffset { get; set; }
}
