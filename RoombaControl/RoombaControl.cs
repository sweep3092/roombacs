namespace Roombacs;

/// <summary>
/// Controls a Roomba robot via the Open Interface protocol.
/// </summary>
public class RoombaControl : IDisposable
{
    private readonly ISerialPort _port;

    /// <summary>
    /// Initializes a new instance using the specified serial port name with a default baud rate of 115200.
    /// </summary>
    /// <param name="port">Serial port name (e.g., "COM3" or "/dev/ttyUSB0").</param>
    public RoombaControl(string port) : this(port, 115200)
    {
    }

    /// <summary>
    /// Initializes a new instance using the specified serial port name and baud rate.
    /// </summary>
    /// <param name="port">Serial port name.</param>
    /// <param name="baudRate">Baud rate for serial communication.</param>
    public RoombaControl(string port, int baudRate) : this(new SystemSerialPort(port, baudRate))
    {
    }

    /// <summary>
    /// Initializes a new instance using the specified <see cref="ISerialPort"/> implementation.
    /// </summary>
    /// <param name="serialPort">Serial port implementation to use for communication.</param>
    public RoombaControl(ISerialPort serialPort)
    {
        _port = serialPort ?? throw new ArgumentNullException(nameof(serialPort));
        _port.Open();
    }

    /// <summary>
    /// Stops the Roomba, powers down, and releases the serial port.
    /// </summary>
    public void Dispose()
    {
        Stop();
        Power();
        _port.Close();
        _port.Dispose();
    }

    #region OI Commands

    /// <summary>
    /// Powers down the Roomba (OI OpCode 133).
    /// </summary>
    public void Power()
    {
        WriteByte(OIOpCode.Power);
    }

    /// <summary>
    /// Starts the OI. Must be sent before any other command (OI OpCode 128).
    /// </summary>
    public void Start()
    {
        WriteByte(OIOpCode.Start);
    }

    /// <summary>
    /// Sets the Roomba's OI mode.
    /// </summary>
    /// <param name="mode">The desired OI mode.</param>
    public void SetOIMode(OIMode mode)
    {
        switch (mode)
        {
            case OIMode.Off:
                Power();
                break;
            case OIMode.Passive:
                Start();
                break;
            case OIMode.Safe:
                WriteBytes(OIOpCode.Safe);
                break;
            case OIMode.Full:
                WriteBytes(OIOpCode.Full);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(mode), mode, "Invalid OI mode.");
        }
    }

    #endregion

    #region Cleaning Commands

    /// <summary>
    /// Starts a normal cleaning cycle (OI OpCode 135).
    /// </summary>
    public void Clean()
    {
        WriteBytes(OIOpCode.Clean);
    }

    /// <summary>
    /// Starts a max cleaning cycle (OI OpCode 136).
    /// </summary>
    public void Max()
    {
        WriteBytes(OIOpCode.Max);
    }

    /// <summary>
    /// Starts a spot cleaning cycle (OI OpCode 134).
    /// </summary>
    public void Spot()
    {
        WriteBytes(OIOpCode.Spot);
    }

    /// <summary>
    /// Sends the Roomba to seek its dock (OI OpCode 143).
    /// </summary>
    public void SeekDock()
    {
        WriteBytes(OIOpCode.SeekDock);
    }

    #endregion

    #region Actuator Commands

    /// <summary>
    /// Rotates approximately 180 degrees in place. This method blocks the calling thread.
    /// </summary>
    public void TurnInPlace()
    {
        byte[] bytes = { 0, 226, 0, 1 };
        Drive(bytes);
        // TODO: 現場で時間測る
        Thread.Sleep(1600);
        Stop();
    }

    /// <summary>
    /// Moves the Roomba forward at the specified speed.
    /// </summary>
    /// <param name="speed">Speed in mm/s (1-500).</param>
    public void GoAhead(int speed)
    {
        if (speed < 0)
            throw new ArgumentOutOfRangeException(nameof(speed), speed, "Speed must be non-negative. Use GoBack for reverse.");

        byte[] velocity = SerializeInt16(speed);
        byte[] bytes = { velocity[0], velocity[1], 100, 0 };
        Drive(bytes);
    }

    /// <summary>
    /// Moves the Roomba backward at the specified speed.
    /// </summary>
    /// <param name="speed">Speed in mm/s (1-500).</param>
    public void GoBack(int speed)
    {
        if (speed < 0)
            throw new ArgumentOutOfRangeException(nameof(speed), speed, "Speed must be non-negative.");

        byte[] velocity = SerializeInt16(-speed);
        byte[] bytes = { velocity[0], velocity[1], 100, 0 };
        Drive(bytes);
    }

    /// <summary>
    /// Turns the Roomba to the right by driving wheels in opposite directions.
    /// </summary>
    /// <param name="speed">Wheel speed in mm/s (1-500).</param>
    public void TurnRight(int speed)
    {
        byte[] velocity = SerializeInt16(speed);
        byte[] revVelocity = SerializeInt16(-speed);
        byte[] bytes = { revVelocity[0], revVelocity[1], velocity[0], velocity[1] };
        DriveDirect(bytes);
    }

    /// <summary>
    /// Turns the Roomba to the left by driving wheels in opposite directions.
    /// </summary>
    /// <param name="speed">Wheel speed in mm/s (1-500).</param>
    public void TurnLeft(int speed)
    {
        byte[] velocity = SerializeInt16(speed);
        byte[] revVelocity = SerializeInt16(-speed);
        byte[] bytes = { velocity[0], velocity[1], revVelocity[0], revVelocity[1] };
        DriveDirect(bytes);
    }

    /// <summary>
    /// Stops all movement.
    /// </summary>
    public void Stop()
    {
        byte[] bytes = { 0, 0, 0, 0 };
        Drive(bytes);
    }

    /// <summary>
    /// Controls the Power LED color and intensity (OI OpCode 139).
    /// </summary>
    /// <param name="color">Power LED color (0 = green, 255 = red).</param>
    /// <param name="intensity">Power LED intensity (0 = off, 255 = full).</param>
    public void Led(byte color = 255, byte intensity = 128)
    {
        WriteBytes(OIOpCode.Leds, 0, color, intensity);
    }

    /// <summary>
    /// Controls the brush and vacuum motors (OI OpCode 138).
    /// </summary>
    /// <param name="mainBrush">Enable main brush.</param>
    /// <param name="vacuum">Enable vacuum.</param>
    /// <param name="sideBrush">Enable side brush.</param>
    public void Motors(bool mainBrush, bool vacuum, bool sideBrush)
    {
        byte bits = 0;
        if (sideBrush) bits |= 0x01;
        if (vacuum) bits |= 0x02;
        if (mainBrush) bits |= 0x04;
        WriteBytes(OIOpCode.Motors, bits);
    }

    /// <summary>
    /// Controls the brush and vacuum motors with PWM duty cycle (OI OpCode 144).
    /// </summary>
    /// <param name="mainBrushPwm">Main brush PWM (-127 to 127). Negative reverses direction.</param>
    /// <param name="sideBrushPwm">Side brush PWM (-127 to 127). Negative reverses direction.</param>
    /// <param name="vacuumPwm">Vacuum PWM (0 to 127).</param>
    public void PwmMotors(int mainBrushPwm, int sideBrushPwm, int vacuumPwm)
    {
        if (mainBrushPwm < -127 || mainBrushPwm > 127)
            throw new ArgumentOutOfRangeException(nameof(mainBrushPwm), "Must be between -127 and 127.");
        if (sideBrushPwm < -127 || sideBrushPwm > 127)
            throw new ArgumentOutOfRangeException(nameof(sideBrushPwm), "Must be between -127 and 127.");
        if (vacuumPwm < 0 || vacuumPwm > 127)
            throw new ArgumentOutOfRangeException(nameof(vacuumPwm), "Must be between 0 and 127.");

        WriteBytes(OIOpCode.PwmMotors, (byte)(sbyte)mainBrushPwm, (byte)(sbyte)sideBrushPwm, (byte)vacuumPwm);
    }

    /// <summary>
    /// Defines a song stored in the Roomba's memory (OI OpCode 140).
    /// </summary>
    /// <param name="songNumber">Song slot (0-3).</param>
    /// <param name="notes">Array of (noteNumber, duration) tuples. Note numbers are MIDI (31-127). Duration is in 1/64ths of a second.</param>
    public void DefineSong(byte songNumber, (byte noteNumber, byte duration)[] notes)
    {
        if (songNumber > 3)
            throw new ArgumentOutOfRangeException(nameof(songNumber), "Song number must be 0-3.");
        if (notes.Length == 0 || notes.Length > 16)
            throw new ArgumentOutOfRangeException(nameof(notes), "Song must have 1-16 notes.");

        var bytes = new byte[3 + notes.Length * 2];
        bytes[0] = OIOpCode.Song;
        bytes[1] = songNumber;
        bytes[2] = (byte)notes.Length;
        for (int i = 0; i < notes.Length; i++)
        {
            bytes[3 + i * 2] = notes[i].noteNumber;
            bytes[3 + i * 2 + 1] = notes[i].duration;
        }
        _port.Write(bytes, 0, bytes.Length);
    }

    /// <summary>
    /// Plays a previously defined song (OI OpCode 141).
    /// </summary>
    /// <param name="songNumber">Song slot (0-3).</param>
    public void PlaySong(byte songNumber)
    {
        if (songNumber > 3)
            throw new ArgumentOutOfRangeException(nameof(songNumber), "Song number must be 0-3.");

        WriteBytes(OIOpCode.Play, songNumber);
    }

    /// <summary>
    /// Simulates a button press on the Roomba (OI OpCode 165).
    /// </summary>
    /// <param name="buttons">Button bitmask.</param>
    public void Buttons(byte buttons)
    {
        WriteBytes(OIOpCode.Buttons, buttons);
    }

    /// <summary>
    /// Sets the cleaning schedule (OI OpCode 167).
    /// Each parameter is a pair of (hour, minute) for that day, or null to skip.
    /// </summary>
    public void Schedule(
        (byte hour, byte minute)? sunday = null,
        (byte hour, byte minute)? monday = null,
        (byte hour, byte minute)? tuesday = null,
        (byte hour, byte minute)? wednesday = null,
        (byte hour, byte minute)? thursday = null,
        (byte hour, byte minute)? friday = null,
        (byte hour, byte minute)? saturday = null)
    {
        byte days = 0;
        if (sunday.HasValue) days |= 0x01;
        if (monday.HasValue) days |= 0x02;
        if (tuesday.HasValue) days |= 0x04;
        if (wednesday.HasValue) days |= 0x08;
        if (thursday.HasValue) days |= 0x10;
        if (friday.HasValue) days |= 0x20;
        if (saturday.HasValue) days |= 0x40;

        WriteBytes(OIOpCode.Schedule, days,
            sunday?.hour ?? 0, sunday?.minute ?? 0,
            monday?.hour ?? 0, monday?.minute ?? 0,
            tuesday?.hour ?? 0, tuesday?.minute ?? 0,
            wednesday?.hour ?? 0, wednesday?.minute ?? 0,
            thursday?.hour ?? 0, thursday?.minute ?? 0,
            friday?.hour ?? 0, friday?.minute ?? 0,
            saturday?.hour ?? 0, saturday?.minute ?? 0);
    }

    /// <summary>
    /// Sets the Roomba's day and time (OI OpCode 168).
    /// </summary>
    /// <param name="day">Day of week (0 = Sunday, 6 = Saturday).</param>
    /// <param name="hour">Hour (0-23).</param>
    /// <param name="minute">Minute (0-59).</param>
    public void SetDayTime(byte day, byte hour, byte minute)
    {
        if (day > 6)
            throw new ArgumentOutOfRangeException(nameof(day), "Day must be 0-6.");
        if (hour > 23)
            throw new ArgumentOutOfRangeException(nameof(hour), "Hour must be 0-23.");
        if (minute > 59)
            throw new ArgumentOutOfRangeException(nameof(minute), "Minute must be 0-59.");

        WriteBytes(OIOpCode.SetDayTime, day, hour, minute);
    }

    #endregion

    #region Sensor Queries

    /// <summary>
    /// Queries the current OI mode.
    /// </summary>
    /// <returns>The current <see cref="OIMode"/>.</returns>
    public OIMode GetOIMode()
    {
        WriteBytes(OIOpCode.Sensors, SensorPacketId.OIMode);
        return (OIMode)_port.ReadByte();
    }

    /// <summary>
    /// Queries the current battery charge in mAh.
    /// </summary>
    public int GetBatteryCharge()
    {
        WriteBytes(OIOpCode.Sensors, SensorPacketId.BatteryCharge);
        return ReadUInt16();
    }

    /// <summary>
    /// Queries the estimated battery capacity in mAh.
    /// </summary>
    public int GetBatteryCapacity()
    {
        WriteBytes(OIOpCode.Sensors, SensorPacketId.BatteryCapacity);
        return ReadUInt16();
    }

    /// <summary>
    /// Calculates the current battery percentage.
    /// </summary>
    public float GetBatteryPercentage()
    {
        float charge = GetBatteryCharge();
        float capacity = GetBatteryCapacity();
        return charge / capacity * 100f;
    }

    /// <summary>
    /// Queries the bumps and wheel drops sensor (bitmask).
    /// </summary>
    public byte GetBumpsAndWheelDrops()
    {
        WriteBytes(OIOpCode.Sensors, SensorPacketId.BumpsAndWheelDrops);
        return (byte)_port.ReadByte();
    }

    /// <summary>
    /// Queries whether a wall is detected.
    /// </summary>
    public bool GetWall()
    {
        WriteBytes(OIOpCode.Sensors, SensorPacketId.Wall);
        return _port.ReadByte() != 0;
    }

    /// <summary>
    /// Queries the left cliff sensor.
    /// </summary>
    public bool GetCliffLeft()
    {
        WriteBytes(OIOpCode.Sensors, SensorPacketId.CliffLeft);
        return _port.ReadByte() != 0;
    }

    /// <summary>
    /// Queries the front-left cliff sensor.
    /// </summary>
    public bool GetCliffFrontLeft()
    {
        WriteBytes(OIOpCode.Sensors, SensorPacketId.CliffFrontLeft);
        return _port.ReadByte() != 0;
    }

    /// <summary>
    /// Queries the front-right cliff sensor.
    /// </summary>
    public bool GetCliffFrontRight()
    {
        WriteBytes(OIOpCode.Sensors, SensorPacketId.CliffFrontRight);
        return _port.ReadByte() != 0;
    }

    /// <summary>
    /// Queries the right cliff sensor.
    /// </summary>
    public bool GetCliffRight()
    {
        WriteBytes(OIOpCode.Sensors, SensorPacketId.CliffRight);
        return _port.ReadByte() != 0;
    }

    /// <summary>
    /// Queries whether a virtual wall is detected.
    /// </summary>
    public bool GetVirtualWall()
    {
        WriteBytes(OIOpCode.Sensors, SensorPacketId.VirtualWall);
        return _port.ReadByte() != 0;
    }

    /// <summary>
    /// Queries the charging state.
    /// </summary>
    /// <returns>0=Not charging, 1=Reconditioning, 2=Full, 3=Trickle, 4=Waiting, 5=Fault.</returns>
    public byte GetChargingState()
    {
        WriteBytes(OIOpCode.Sensors, SensorPacketId.ChargingState);
        return (byte)_port.ReadByte();
    }

    /// <summary>
    /// Queries the battery voltage in millivolts.
    /// </summary>
    public int GetVoltage()
    {
        WriteBytes(OIOpCode.Sensors, SensorPacketId.Voltage);
        return ReadUInt16();
    }

    /// <summary>
    /// Queries the battery current in milliamps (negative when discharging).
    /// </summary>
    public int GetCurrent()
    {
        WriteBytes(OIOpCode.Sensors, SensorPacketId.Current);
        return ReadInt16();
    }

    /// <summary>
    /// Queries the battery temperature in degrees Celsius.
    /// </summary>
    public int GetTemperature()
    {
        WriteBytes(OIOpCode.Sensors, SensorPacketId.Temperature);
        return (sbyte)_port.ReadByte();
    }

    /// <summary>
    /// Queries the distance traveled since last request in mm (signed).
    /// </summary>
    public int GetDistance()
    {
        WriteBytes(OIOpCode.Sensors, SensorPacketId.Distance);
        return ReadInt16();
    }

    /// <summary>
    /// Queries the angle turned since last request in degrees (signed).
    /// </summary>
    public int GetAngle()
    {
        WriteBytes(OIOpCode.Sensors, SensorPacketId.Angle);
        return ReadInt16();
    }

    /// <summary>
    /// Requests multiple sensor packets at once (OI OpCode 149).
    /// </summary>
    /// <param name="packetIds">Sensor packet IDs to query.</param>
    /// <returns>Raw byte array containing the response data.</returns>
    public byte[] QueryList(params byte[] packetIds)
    {
        if (packetIds.Length == 0 || packetIds.Length > 255)
            throw new ArgumentOutOfRangeException(nameof(packetIds), "Must request 1-255 packets.");

        var command = new byte[2 + packetIds.Length];
        command[0] = OIOpCode.QueryList;
        command[1] = (byte)packetIds.Length;
        Array.Copy(packetIds, 0, command, 2, packetIds.Length);
        _port.Write(command, 0, command.Length);

        int totalBytes = 0;
        foreach (var id in packetIds)
            totalBytes += GetSensorPacketSize(id);

        var result = new byte[totalBytes];
        for (int i = 0; i < totalBytes; i++)
            result[i] = (byte)_port.ReadByte();

        return result;
    }

    #endregion

    #region Async Sensor Queries

    /// <summary>
    /// Asynchronously queries the current OI mode.
    /// </summary>
    public async Task<OIMode> GetOIModeAsync(CancellationToken cancellationToken = default)
    {
        await WriteBytesAsync(cancellationToken, OIOpCode.Sensors, SensorPacketId.OIMode);
        return (OIMode)await _port.ReadByteAsync(cancellationToken);
    }

    /// <summary>
    /// Asynchronously queries the current battery charge in mAh.
    /// </summary>
    public async Task<int> GetBatteryChargeAsync(CancellationToken cancellationToken = default)
    {
        await WriteBytesAsync(cancellationToken, OIOpCode.Sensors, SensorPacketId.BatteryCharge);
        return await ReadUInt16Async(cancellationToken);
    }

    /// <summary>
    /// Asynchronously queries the estimated battery capacity in mAh.
    /// </summary>
    public async Task<int> GetBatteryCapacityAsync(CancellationToken cancellationToken = default)
    {
        await WriteBytesAsync(cancellationToken, OIOpCode.Sensors, SensorPacketId.BatteryCapacity);
        return await ReadUInt16Async(cancellationToken);
    }

    /// <summary>
    /// Asynchronously calculates the current battery percentage.
    /// </summary>
    public async Task<float> GetBatteryPercentageAsync(CancellationToken cancellationToken = default)
    {
        float charge = await GetBatteryChargeAsync(cancellationToken);
        float capacity = await GetBatteryCapacityAsync(cancellationToken);
        return charge / capacity * 100f;
    }

    /// <summary>
    /// Asynchronously queries the battery voltage in millivolts.
    /// </summary>
    public async Task<int> GetVoltageAsync(CancellationToken cancellationToken = default)
    {
        await WriteBytesAsync(cancellationToken, OIOpCode.Sensors, SensorPacketId.Voltage);
        return await ReadUInt16Async(cancellationToken);
    }

    /// <summary>
    /// Asynchronously queries the battery current in milliamps.
    /// </summary>
    public async Task<int> GetCurrentAsync(CancellationToken cancellationToken = default)
    {
        await WriteBytesAsync(cancellationToken, OIOpCode.Sensors, SensorPacketId.Current);
        return await ReadInt16Async(cancellationToken);
    }

    /// <summary>
    /// Asynchronously queries the battery temperature in degrees Celsius.
    /// </summary>
    public async Task<int> GetTemperatureAsync(CancellationToken cancellationToken = default)
    {
        await WriteBytesAsync(cancellationToken, OIOpCode.Sensors, SensorPacketId.Temperature);
        return (sbyte)await _port.ReadByteAsync(cancellationToken);
    }

    /// <summary>
    /// Rotates approximately 180 degrees in place asynchronously.
    /// </summary>
    public async Task TurnInPlaceAsync(CancellationToken cancellationToken = default)
    {
        byte[] bytes = { 0, 226, 0, 1 };
        Drive(bytes);
        await Task.Delay(1600, cancellationToken);
        Stop();
    }

    #endregion

    #region Internal Helpers

    /// <summary>
    /// Sends a Drive command (OI OpCode 137) with velocity and radius bytes.
    /// </summary>
    internal void Drive(byte[] bytes)
    {
        if (bytes.Length != 4)
            throw new ArgumentException("4 bytes required for drive command.", nameof(bytes));

        WriteBytes(OIOpCode.Drive, bytes[0], bytes[1], bytes[2], bytes[3]);
    }

    /// <summary>
    /// Sends a DriveDirect command (OI OpCode 145) with individual wheel velocity bytes.
    /// </summary>
    internal void DriveDirect(byte[] bytes)
    {
        if (bytes.Length != 4)
            throw new ArgumentException("4 bytes required for drive direct command.", nameof(bytes));

        WriteBytes(OIOpCode.DriveDirect, bytes[0], bytes[1], bytes[2], bytes[3]);
    }

    /// <summary>
    /// Serializes a signed 16-bit integer into two bytes (big-endian, two's complement).
    /// </summary>
    internal static byte[] SerializeInt16(int value)
    {
        if (value > 500 || value < -500)
            throw new ArgumentOutOfRangeException(nameof(value), "Velocity must be between -500 and 500.");

        var v = (short)value;
        return [(byte)(v >> 8), (byte)(v & 0xFF)];
    }

    private void WriteByte(byte command)
    {
        byte[] buffer = [command];
        _port.Write(buffer, 0, 1);
    }

    private void WriteBytes(params byte[] bytes)
    {
        _port.Write(bytes, 0, bytes.Length);
    }

    private int ReadInt16()
    {
        int high = _port.ReadByte();
        int low = _port.ReadByte();
        return (short)((high << 8) | low);
    }

    private int ReadUInt16()
    {
        int high = _port.ReadByte();
        int low = _port.ReadByte();
        return (high << 8) | low;
    }

    private async Task WriteBytesAsync(CancellationToken cancellationToken, params byte[] bytes)
    {
        await _port.WriteAsync(bytes, 0, bytes.Length, cancellationToken);
    }

    private async Task<int> ReadInt16Async(CancellationToken cancellationToken)
    {
        int high = await _port.ReadByteAsync(cancellationToken);
        int low = await _port.ReadByteAsync(cancellationToken);
        return (short)((high << 8) | low);
    }

    private async Task<int> ReadUInt16Async(CancellationToken cancellationToken)
    {
        int high = await _port.ReadByteAsync(cancellationToken);
        int low = await _port.ReadByteAsync(cancellationToken);
        return (high << 8) | low;
    }

    /// <summary>
    /// Returns the data size in bytes for a given sensor packet ID.
    /// </summary>
    private static int GetSensorPacketSize(byte packetId) => packetId switch
    {
        SensorPacketId.BumpsAndWheelDrops => 1,
        SensorPacketId.Wall => 1,
        SensorPacketId.CliffLeft => 1,
        SensorPacketId.CliffFrontLeft => 1,
        SensorPacketId.CliffFrontRight => 1,
        SensorPacketId.CliffRight => 1,
        SensorPacketId.VirtualWall => 1,
        SensorPacketId.WheelOvercurrents => 1,
        SensorPacketId.DirtDetect => 1,
        SensorPacketId.InfraredCharacterOmni => 1,
        SensorPacketId.Distance => 2,
        SensorPacketId.Angle => 2,
        SensorPacketId.ChargingState => 1,
        SensorPacketId.Voltage => 2,
        SensorPacketId.Current => 2,
        SensorPacketId.Temperature => 1,
        SensorPacketId.BatteryCharge => 2,
        SensorPacketId.BatteryCapacity => 2,
        SensorPacketId.WallSignal => 2,
        SensorPacketId.CliffLeftSignal => 2,
        SensorPacketId.CliffFrontLeftSignal => 2,
        SensorPacketId.CliffFrontRightSignal => 2,
        SensorPacketId.CliffRightSignal => 2,
        SensorPacketId.OIMode => 1,
        SensorPacketId.SongNumber => 1,
        SensorPacketId.SongPlaying => 1,
        SensorPacketId.RequestedVelocity => 2,
        SensorPacketId.RequestedRadius => 2,
        SensorPacketId.RequestedRightVelocity => 2,
        SensorPacketId.RequestedLeftVelocity => 2,
        SensorPacketId.LeftEncoderCounts => 2,
        SensorPacketId.RightEncoderCounts => 2,
        SensorPacketId.LightBumper => 1,
        SensorPacketId.LeftMotorCurrent => 2,
        SensorPacketId.RightMotorCurrent => 2,
        SensorPacketId.MainBrushMotorCurrent => 2,
        SensorPacketId.SideBrushMotorCurrent => 2,
        SensorPacketId.Stasis => 1,
        _ => throw new ArgumentOutOfRangeException(nameof(packetId), $"Unknown sensor packet ID: {packetId}")
    };

    #endregion
}
