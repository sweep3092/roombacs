namespace Roombacs;

/// <summary>
/// Roomba Open Interface sensor packet IDs.
/// </summary>
public static class SensorPacketId
{
    /// <summary>Bumps and wheel drops (1 byte, bitmask).</summary>
    public const byte BumpsAndWheelDrops = 7;

    /// <summary>Wall detected (1 byte, bool).</summary>
    public const byte Wall = 8;

    /// <summary>Left cliff detected (1 byte, bool).</summary>
    public const byte CliffLeft = 9;

    /// <summary>Front-left cliff detected (1 byte, bool).</summary>
    public const byte CliffFrontLeft = 10;

    /// <summary>Front-right cliff detected (1 byte, bool).</summary>
    public const byte CliffFrontRight = 11;

    /// <summary>Right cliff detected (1 byte, bool).</summary>
    public const byte CliffRight = 12;

    /// <summary>Virtual wall detected (1 byte, bool).</summary>
    public const byte VirtualWall = 13;

    /// <summary>Wheel overcurrents (1 byte, bitmask).</summary>
    public const byte WheelOvercurrents = 14;

    /// <summary>Dirt detect level (1 byte, 0-255).</summary>
    public const byte DirtDetect = 15;

    /// <summary>IR character received by omni sensor (1 byte).</summary>
    public const byte InfraredCharacterOmni = 17;

    /// <summary>Distance traveled since last request (2 bytes, signed, mm).</summary>
    public const byte Distance = 19;

    /// <summary>Angle turned since last request (2 bytes, signed, degrees).</summary>
    public const byte Angle = 20;

    /// <summary>Charging state (1 byte).</summary>
    public const byte ChargingState = 21;

    /// <summary>Battery voltage (2 bytes, unsigned, mV).</summary>
    public const byte Voltage = 22;

    /// <summary>Battery current (2 bytes, signed, mA).</summary>
    public const byte Current = 23;

    /// <summary>Battery temperature (1 byte, signed, degrees C).</summary>
    public const byte Temperature = 24;

    /// <summary>Current battery charge (2 bytes, unsigned, mAh).</summary>
    public const byte BatteryCharge = 25;

    /// <summary>Estimated battery capacity (2 bytes, unsigned, mAh).</summary>
    public const byte BatteryCapacity = 26;

    /// <summary>Wall signal strength (2 bytes, unsigned, 0-1023).</summary>
    public const byte WallSignal = 27;

    /// <summary>Left cliff signal strength (2 bytes, unsigned, 0-4095).</summary>
    public const byte CliffLeftSignal = 28;

    /// <summary>Front-left cliff signal strength (2 bytes, unsigned, 0-4095).</summary>
    public const byte CliffFrontLeftSignal = 29;

    /// <summary>Front-right cliff signal strength (2 bytes, unsigned, 0-4095).</summary>
    public const byte CliffFrontRightSignal = 30;

    /// <summary>Right cliff signal strength (2 bytes, unsigned, 0-4095).</summary>
    public const byte CliffRightSignal = 31;

    /// <summary>Current OI mode (1 byte).</summary>
    public const byte OIMode = 35;

    /// <summary>Currently selected song number (1 byte).</summary>
    public const byte SongNumber = 36;

    /// <summary>Whether a song is currently playing (1 byte, bool).</summary>
    public const byte SongPlaying = 37;

    /// <summary>Requested velocity (2 bytes, signed, mm/s).</summary>
    public const byte RequestedVelocity = 39;

    /// <summary>Requested radius (2 bytes, signed, mm).</summary>
    public const byte RequestedRadius = 40;

    /// <summary>Requested right wheel velocity (2 bytes, signed, mm/s).</summary>
    public const byte RequestedRightVelocity = 41;

    /// <summary>Requested left wheel velocity (2 bytes, signed, mm/s).</summary>
    public const byte RequestedLeftVelocity = 42;

    /// <summary>Left encoder counts (2 bytes, unsigned).</summary>
    public const byte LeftEncoderCounts = 43;

    /// <summary>Right encoder counts (2 bytes, unsigned).</summary>
    public const byte RightEncoderCounts = 44;

    /// <summary>Light bumper (1 byte, bitmask).</summary>
    public const byte LightBumper = 45;

    /// <summary>Left motor current (2 bytes, signed, mA).</summary>
    public const byte LeftMotorCurrent = 54;

    /// <summary>Right motor current (2 bytes, signed, mA).</summary>
    public const byte RightMotorCurrent = 55;

    /// <summary>Main brush motor current (2 bytes, signed, mA).</summary>
    public const byte MainBrushMotorCurrent = 56;

    /// <summary>Side brush motor current (2 bytes, signed, mA).</summary>
    public const byte SideBrushMotorCurrent = 57;

    /// <summary>Whether Roomba is stasis (moving forward) (1 byte, bool).</summary>
    public const byte Stasis = 58;
}
