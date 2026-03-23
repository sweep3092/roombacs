using System.IO.Ports;

namespace Roombacs;

/// <summary>
/// Wrapper around <see cref="System.IO.Ports.SerialPort"/> implementing <see cref="ISerialPort"/>.
/// </summary>
public sealed class SystemSerialPort : ISerialPort
{
    private readonly SerialPort _port;

    /// <summary>
    /// Initializes a new instance with the specified port name and baud rate.
    /// </summary>
    public SystemSerialPort(string portName, int baudRate = 115200)
    {
        _port = new SerialPort(portName, baudRate, Parity.None, 8, StopBits.One);
    }

    /// <inheritdoc/>
    public void Open() => _port.Open();

    /// <inheritdoc/>
    public void Close() => _port.Close();

    /// <inheritdoc/>
    public bool IsOpen => _port.IsOpen;

    /// <inheritdoc/>
    public void Write(byte[] buffer, int offset, int count) => _port.Write(buffer, offset, count);

    /// <inheritdoc/>
    public int ReadByte() => _port.ReadByte();

    /// <inheritdoc/>
    public async Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken = default)
    {
        await _port.BaseStream.WriteAsync(buffer.AsMemory(offset, count), cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<int> ReadByteAsync(CancellationToken cancellationToken = default)
    {
        var buffer = new byte[1];
        int bytesRead = await _port.BaseStream.ReadAsync(buffer.AsMemory(0, 1), cancellationToken);
        return bytesRead > 0 ? buffer[0] : -1;
    }

    /// <inheritdoc/>
    public void Dispose() => _port.Dispose();
}
