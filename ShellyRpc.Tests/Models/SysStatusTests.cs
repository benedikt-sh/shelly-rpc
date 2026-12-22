using ShellyRpc.Components.Sys;

namespace ShellyRpc.Tests.Models;

public class SysStatusTests
{
	[Theory]
	[InlineData(Fixture.PlusPlugS, "AABBCCDDEEFF", 595443L, 250544L, 133236L, 393216L, 114688L)]
	[InlineData(Fixture.PlugSG3, "112233445566", 578L, 272204L, 142132L, 917504L, 421888L)]
	public void Deserialize_ReadsSystemState(
		string device,
		string mac,
		long uptime,
		long ramSize,
		long ramFree,
		long fsSize,
		long fsFree
	)
	{
		SysStatus status = Load(device);

		Assert.Equal(mac, status.Mac);
		Assert.False(status.RestartRequired);
		Assert.Equal(uptime, status.Uptime);
		Assert.Equal(ramSize, status.RamSize);
		Assert.Equal(ramFree, status.RamFree);
		Assert.Equal(fsSize, status.FsSize);
		Assert.Equal(fsFree, status.FsFree);
		Assert.Equal(3600, status.UtcOffset);
	}

	[Fact]
	public void Deserialize_ReadsAvailableUpdates()
	{
		SysStatus status = Load(Fixture.PlugSG3);

		Assert.Null(status.AvailableUpdates.Stable);
		Assert.Equal("2.2.2-beta1", status.AvailableUpdates.Beta?.Version);
	}

	[Fact]
	public void Deserialize_AvailableUpdatesAreEmpty_WhenNoUpdateExists()
	{
		SysStatus status = Load(Fixture.PlusPlugS);

		Assert.Null(status.AvailableUpdates.Stable);
		Assert.Null(status.AvailableUpdates.Beta);
		Assert.Null(status.BtHomeControlRevision);
		Assert.Null(status.WakeupReason);
	}

	[Fact]
	public void Deserialize_ReadsStateOfBackupAndProvisioning()
	{
		SysStatus status = Load(Fixture.Documentation);

		Assert.Equal("/backup.zip", status.Backup?.Href);
		Assert.Equal(1758267551, status.Backup?.Created);
		Assert.False(status.DefaultConfig?.Exists);
		Assert.Equal(57280, status.DefaultConfig?.MaxSize);
		Assert.Equal("pending", status.Provisioning?.Stage);
		Assert.Equal(900, status.Provisioning?.Duration);
		Assert.Null(status.Discovery);
	}

	private static SysStatus Load(string device)
	{
		return Fixture.Deserialize(device, "Sys.GetStatus", ShellyRpcJsonSerializerContext.Default.SysStatus);
	}
}
