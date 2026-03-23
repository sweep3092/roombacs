namespace Roombacs;

/// <summary>
/// Roomba Open Interface command opcodes.
/// </summary>
public static class OIOpCode
{
    /// <summary>Start the OI. Must be sent before any other command.</summary>
    public const byte Start = 128;

    /// <summary>Set OI to Safe mode.</summary>
    public const byte Safe = 131;

    /// <summary>Set OI to Full mode.</summary>
    public const byte Full = 132;

    /// <summary>Power down the Roomba.</summary>
    public const byte Power = 133;

    /// <summary>Start a spot cleaning cycle.</summary>
    public const byte Spot = 134;

    /// <summary>Start a normal cleaning cycle.</summary>
    public const byte Clean = 135;

    /// <summary>Start a max cleaning cycle.</summary>
    public const byte Max = 136;

    /// <summary>Control Roomba's drive wheels.</summary>
    public const byte Drive = 137;

    /// <summary>Control the brush and vacuum motors.</summary>
    public const byte Motors = 138;

    /// <summary>Control the LEDs on the Roomba.</summary>
    public const byte Leds = 139;

    /// <summary>Define a song to be played later.</summary>
    public const byte Song = 140;

    /// <summary>Play a previously defined song.</summary>
    public const byte Play = 141;

    /// <summary>Request a single sensor packet.</summary>
    public const byte Sensors = 142;

    /// <summary>Send Roomba to seek its dock.</summary>
    public const byte SeekDock = 143;

    /// <summary>Control brush and vacuum motors with PWM.</summary>
    public const byte PwmMotors = 144;

    /// <summary>Control each wheel independently.</summary>
    public const byte DriveDirect = 145;

    /// <summary>Control digital output pins.</summary>
    public const byte DigitalOutputs = 147;

    /// <summary>Start a stream of sensor data.</summary>
    public const byte Stream = 148;

    /// <summary>Request a list of sensor packets.</summary>
    public const byte QueryList = 149;

    /// <summary>Pause or resume a sensor data stream.</summary>
    public const byte PauseResumeStream = 150;

    /// <summary>Control scheduling LEDs.</summary>
    public const byte SchedulingLeds = 162;

    /// <summary>Control the 4 7-segment displays.</summary>
    public const byte LedsAscii = 164;

    /// <summary>Simulate button presses.</summary>
    public const byte Buttons = 165;

    /// <summary>Set the cleaning schedule.</summary>
    public const byte Schedule = 167;

    /// <summary>Set Roomba's day and time.</summary>
    public const byte SetDayTime = 168;
}
