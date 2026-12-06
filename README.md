# shelly-rpc

Unofficial .NET client for the local RPC API of Shelly Gen2 and newer devices.

Not affiliated with or endorsed by Shelly Group.

## Installation

```bash
dotnet add package ShellyRpc
```

## Usage

### With dependency injection

```csharp
services.AddShellyRpc();

IShellyClientFactory factory = serviceProvider.GetRequiredService<IShellyClientFactory>();
```

### Without dependency injection

```csharp
using var factory = new ShellyClientFactory();
```

### Calling a device

Both factories work the same way. Create one device per Shelly and call its components:

```csharp
IShellyDevice plug = factory.Create(
	new ShellyDeviceConfiguration
	{
		BaseUrl  = "http://192.168.1.10",
		Password = "secret",
	}
);

SwitchStatus status = await plug.Switch.GetSwitchStatusAsync();
```

`Username` defaults to `admin`. `RequestTimeout` defaults to one second.

## Supported methods

- `Shelly.GetDeviceInfo`
- `Switch.GetStatus`
- `Switch.GetConfig`
- `Sys.GetStatus`
- `WiFi.GetStatus`
