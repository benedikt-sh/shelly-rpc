using System.Text.Json;

namespace ShellyRpc.Components.Script;

internal sealed class ScriptClient(RpcHttpClient httpClient)
	: IScriptClient
{
	private const string GetScriptStatusRoute = "/rpc/Script.GetStatus?id={0}";

	private const string GetScriptConfigRoute = "/rpc/Script.GetConfig?id={0}";

	private const string SetScriptConfigRoute = "/rpc/Script.SetConfig";

	private const string ListScriptsRoute = "/rpc/Script.List";

	private const string CreateScriptRoute = "/rpc/Script.Create";

	private const string DeleteScriptRoute = "/rpc/Script.Delete";

	private const string StartScriptRoute = "/rpc/Script.Start";

	private const string StopScriptRoute = "/rpc/Script.Stop";

	private const string PutCodeRoute = "/rpc/Script.PutCode";

	private const string GetCodeRoute = "/rpc/Script.GetCode?id={0}&offset={1}{2}";

	private const string EvalRoute = "/rpc/Script.Eval";

	/// <inheritdoc />
	public async Task<ScriptStatus> GetScriptStatusAsync(
		int scriptId,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetScriptStatusRoute.Replace(
					"{0}",
					scriptId.ToString()
				),
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.ScriptStatus
			)
			?? throw new DeserializationException(GetScriptStatusRoute);
	}

	/// <inheritdoc />
	public async Task<ScriptConfig> GetScriptConfigAsync(
		int scriptId,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetScriptConfigRoute.Replace(
					"{0}",
					scriptId.ToString()
				),
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.ScriptConfig
			)
			?? throw new DeserializationException(GetScriptConfigRoute);
	}

	/// <inheritdoc />
	public async Task<SetConfigResult> SetScriptConfigAsync(
		int scriptId,
		ScriptConfigUpdate config,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				SetScriptConfigRoute,
				new ScriptSetConfigParameters
				{
					Id     = scriptId,
					Config = config,
				},
				ShellyRpcJsonSerializerContext.Default.ScriptSetConfigParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.SetConfigResult
			)
			?? throw new DeserializationException(SetScriptConfigRoute);
	}

	/// <inheritdoc />
	public async Task<ScriptList> ListScriptsAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				ListScriptsRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.ScriptList
			)
			?? throw new DeserializationException(ListScriptsRoute);
	}

	/// <inheritdoc />
	public async Task<ScriptCreateResult> CreateScriptAsync(
		string? name = null,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				CreateScriptRoute,
				new ScriptCreateParameters
				{
					Name = name,
				},
				ShellyRpcJsonSerializerContext.Default.ScriptCreateParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.ScriptCreateResult
			)
			?? throw new DeserializationException(CreateScriptRoute);
	}

	/// <inheritdoc />
	public async Task DeleteScriptAsync(
		int scriptId,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				DeleteScriptRoute,
				new ScriptDeleteParameters
				{
					Id = scriptId,
				},
				ShellyRpcJsonSerializerContext.Default.ScriptDeleteParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();
	}

	/// <inheritdoc />
	public async Task<ScriptStateChangeResult> StartScriptAsync(
		int scriptId,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				StartScriptRoute,
				new ScriptStartParameters
				{
					Id = scriptId,
				},
				ShellyRpcJsonSerializerContext.Default.ScriptStartParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.ScriptStateChangeResult
			)
			?? throw new DeserializationException(StartScriptRoute);
	}

	/// <inheritdoc />
	public async Task<ScriptStateChangeResult> StopScriptAsync(
		int scriptId,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				StopScriptRoute,
				new ScriptStopParameters
				{
					Id = scriptId,
				},
				ShellyRpcJsonSerializerContext.Default.ScriptStopParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.ScriptStateChangeResult
			)
			?? throw new DeserializationException(StopScriptRoute);
	}

	/// <inheritdoc />
	public async Task<ScriptPutCodeResult> PutCodeAsync(
		int scriptId,
		string code,
		bool append = false,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				PutCodeRoute,
				new ScriptPutCodeParameters
				{
					Id     = scriptId,
					Code   = code,
					Append = append,
				},
				ShellyRpcJsonSerializerContext.Default.ScriptPutCodeParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.ScriptPutCodeResult
			)
			?? throw new DeserializationException(PutCodeRoute);
	}

	/// <inheritdoc />
	public async Task<ScriptCode> GetCodeAsync(
		int scriptId,
		int offset = 0,
		int? length = null,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetCodeRoute
					.Replace("{0}", scriptId.ToString())
					.Replace("{1}", offset.ToString())
					.Replace("{2}", length == null ? string.Empty : $"&len={length}"),
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.ScriptCode
			)
			?? throw new DeserializationException(GetCodeRoute);
	}

	/// <inheritdoc />
	public async Task<ScriptEvalResult> EvalAsync(
		int scriptId,
		string code,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				EvalRoute,
				new ScriptEvalParameters
				{
					Id   = scriptId,
					Code = code,
				},
				ShellyRpcJsonSerializerContext.Default.ScriptEvalParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.ScriptEvalResult
			)
			?? throw new DeserializationException(EvalRoute);
	}
}
