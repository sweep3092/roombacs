namespace Roombacs;

/// <summary>
/// Abstraction over a serial port for testability.
/// </summary>
public interface ISerialPort : IDisposable
{
    /// <summary>Opens the serial port connection.</summary>
    void Open();

    /// <summary>Closes the serial port connection.</summary>
    void Close();

    /// <summary>Gets a value indicating whether the serial port is open.</summary>
    bool IsOpen { get; }

    /// <summary>Writes a byte array to the serial port.</summary>
    void Write(byte[] buffer, int offset, int count);

    /// <summary>Reads a single byte from the serial port.</summary>
    int ReadByte();

    /// <summary>Writes a byte array to the serial port asynchronously.</summary>
    Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken = default);

    /// <summary>Reads a single byte from the serial port asynchronously.</summary>
    Task<int> ReadByteAsync(CancellationToken cancellationToken = default);
}
