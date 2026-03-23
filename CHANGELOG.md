# Changelog

## v2.0.0

### Breaking Changes

- **Target framework**: Migrated from .NET Framework 4.5 to .NET 8.0
- **`OIMode`**: Changed from `internal struct` with `const int` fields to `public enum` with values `Off`, `Passive`, `Safe`, `Full`
- **`SetOIMode`**: Parameter type changed from `int` to `OIMode` enum
- **`LED`**: Renamed to `Led`, now accepts `color` and `intensity` parameters (previously ignored its parameter)
- **`Stop`**: Now sends velocity=0 and radius=0 instead of radius=0x8000

### Bug Fixes

- Fixed `serialize_velocity` crash when velocity is 0 (hex string too short for Substring)
- Fixed `serialize_velocity` boundary error excluding velocity=255 from fast path
- Fixed two-byte sensor reads (`GetBatteryCharge`, `GetBatteryCapacity`) producing incorrect values for certain byte combinations due to hex string concatenation
- Fixed `LED` method ignoring its `color` parameter
- Fixed `OIMode` being `internal` (inaccessible to library consumers)

### New Features

- **`ISerialPort` interface**: Enables dependency injection and unit testing with mock serial ports
- **Motor control**: `Motors()` for on/off, `PwmMotors()` for PWM duty cycle control
- **Song support**: `DefineSong()` and `PlaySong()` for defining and playing melodies
- **Scheduling**: `Schedule()` for cleaning schedules, `SetDayTime()` for clock setting
- **Button simulation**: `Buttons()` for simulating button presses
- **Extended sensors**: Wall, Cliff (4 directions), VirtualWall, ChargingState, Voltage, Current, Temperature, Distance, Angle, BumpsAndWheelDrops
- **Batch sensor query**: `QueryList()` for querying multiple sensors at once
- **Async support**: Async versions of sensor queries and `TurnInPlaceAsync` with CancellationToken support
- **Named constants**: `OIOpCode` and `SensorPacketId` for all Roomba OI protocol constants
- **CI/CD**: GitHub Actions workflow for automated build and test

### Internal Improvements

- Converted to SDK-style project format
- Replaced string-based hex serialization with bitwise operations
- Replaced magic numbers with named constants
- Enabled nullable reference types
- Added XML documentation on all public APIs

## v1.0.0

Initial release targeting .NET Framework 4.5.
