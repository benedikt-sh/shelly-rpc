using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace ShellyRpc.Tests;

internal static class Fixture
{
	public const string PlusPlugS = "PlusPlugS-1.7.6";

	public const string PlugSG3 = "PlugSG3-2.2.0";

	/// <summary>
	///		Example responses of the official API documentation.
	/// </summary>
	public const string Documentation = "Documentation";

	public static bool Exists(string device, string method)
	{
		return File.Exists(GetPath(device, method));
	}

	public static string Read(string device, string method)
	{
		return File.ReadAllText(GetPath(device, method));
	}

	public static T Deserialize<T>(string device, string method, JsonTypeInfo<T> typeInfo)
	{
		return JsonSerializer.Deserialize(Read(device, method), typeInfo)
			?? throw new InvalidOperationException($"Fixture {GetPath(device, method)} deserialized to null");
	}

	private static string GetPath(string device, string method)
	{
		return Path.Combine(AppContext.BaseDirectory, "Fixtures", device, $"{method}.json");
	}
}
