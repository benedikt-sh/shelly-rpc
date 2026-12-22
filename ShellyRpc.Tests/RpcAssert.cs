namespace ShellyRpc.Tests;

internal static class RpcAssert
{
	/// <summary>
	///		Asserts the request sent by a client method. The device answers with the documented example response of the
	///		method, or with <c>null</c> if there is none.
	/// </summary>
	public static async Task SendsAsync(
		Func<IShellyDevice, CancellationToken, Task> call,
		string request,
		string? body = null
	)
	{
		string method = request.Split('/', '?')[2];

		var stub = new StubDevice(
			Fixture.Exists(Fixture.Documentation, method) ? Fixture.Read(Fixture.Documentation, method) : "null"
		);

		await call(stub.Create(), TestContext.Current.CancellationToken);

		Assert.Equal(request, stub.Request);
		Assert.Equal(body, stub.Body);
	}
}
