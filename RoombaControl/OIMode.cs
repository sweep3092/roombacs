namespace Roombacs;

/// <summary>
/// Roomba Open Interface operating modes.
/// </summary>
public enum OIMode
{
    /// <summary>OI is off. All serial commands are ignored.</summary>
    Off = 0,

    /// <summary>Passive mode. Roomba reports sensor data but ignores actuator commands.</summary>
    Passive = 1,

    /// <summary>Safe mode. Full control with safety features (cliff, wheel drop detection).</summary>
    Safe = 2,

    /// <summary>Full mode. Full control with no safety restrictions.</summary>
    Full = 3
}
