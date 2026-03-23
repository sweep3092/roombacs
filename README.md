# Roombacs

[![Build and Test](https://github.com/sweep3092/roombacs/actions/workflows/build-and-test.yml/badge.svg)](https://github.com/sweep3092/roombacs/actions/workflows/build-and-test.yml)

Roomba control library for C# / .NET

## Requirements

- .NET 8.0 or later
- Docker (optional, for building and testing without a local .NET SDK)

## Getting Started

### 1. Add namespace

```cs
using Roombacs;
```

### 2. Create instance

```cs
// Default baud rate (115200)
using var rc = new RoombaControl("COM3");

// Custom baud rate
using var rc = new RoombaControl("COM3", 9600);

// With custom ISerialPort implementation (for testing or custom transport)
using var rc = new RoombaControl(mySerialPort);
```

### 3. Initialize the Roomba

```cs
rc.Start();
rc.SetOIMode(OIMode.Safe);
```

### 4. Send Commands

```cs
// Drive forward at 300 mm/s for 5 seconds
rc.GoAhead(300);
await Task.Delay(5000);
rc.Stop();

// Control motors
rc.Motors(mainBrush: true, vacuum: true, sideBrush: true);

// Play a song
rc.DefineSong(0, new (byte, byte)[] { (72, 16), (76, 16), (79, 32) });
rc.PlaySong(0);

// Set schedule
rc.Schedule(monday: (9, 0), wednesday: (9, 0), friday: (9, 0));
```

### 5. Read Sensors

```cs
// Individual sensor queries
float battery = rc.GetBatteryPercentage();
bool wall = rc.GetWall();
int voltage = rc.GetVoltage();
int temperature = rc.GetTemperature();

// Async sensor queries
OIMode mode = await rc.GetOIModeAsync();
int charge = await rc.GetBatteryChargeAsync();

// Batch query
byte[] data = rc.QueryList(SensorPacketId.BatteryCharge, SensorPacketId.Temperature);
```

## Supported Commands

| Category | Commands |
|----------|----------|
| OI Control | Start, Power, SetOIMode (Off/Passive/Safe/Full) |
| Cleaning | Clean, Max, Spot, SeekDock |
| Movement | GoAhead, GoBack, TurnLeft, TurnRight, TurnInPlace, Stop |
| Motors | Motors, PwmMotors |
| LEDs | Led |
| Song | DefineSong, PlaySong |
| Scheduling | Schedule, SetDayTime, Buttons |
| Sensors | GetOIMode, GetBatteryCharge/Capacity/Percentage, GetWall, GetCliffLeft/FrontLeft/FrontRight/Right, GetVirtualWall, GetChargingState, GetVoltage, GetCurrent, GetTemperature, GetDistance, GetAngle, GetBumpsAndWheelDrops, QueryList |
| Async | GetOIModeAsync, GetBatteryChargeAsync/CapacityAsync/PercentageAsync, GetVoltageAsync, GetCurrentAsync, GetTemperatureAsync, TurnInPlaceAsync |

## Development

### With local .NET SDK

```sh
dotnet build
dotnet test
```

### With Docker

```sh
docker compose run --rm dotnet dotnet build
docker compose run --rm dotnet dotnet test
```

## License

MIT License - see [LICENSE.txt](LICENSE.txt)
