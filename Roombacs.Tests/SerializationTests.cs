using Xunit;

namespace Roombacs.Tests;

public class SerializationTests
{
    [Theory]
    [InlineData(0, 0x00, 0x00)]
    [InlineData(1, 0x00, 0x01)]
    [InlineData(100, 0x00, 0x64)]
    [InlineData(255, 0x00, 0xFF)]
    [InlineData(256, 0x01, 0x00)]
    [InlineData(500, 0x01, 0xF4)]
    [InlineData(-1, 0xFF, 0xFF)]
    [InlineData(-100, 0xFF, 0x9C)]
    [InlineData(-500, 0xFE, 0x0C)]
    public void SerializeInt16_ReturnsCorrectBytes(int value, byte expectedHigh, byte expectedLow)
    {
        byte[] result = RoombaControl.SerializeInt16(value);

        Assert.Equal(2, result.Length);
        Assert.Equal(expectedHigh, result[0]);
        Assert.Equal(expectedLow, result[1]);
    }

    [Theory]
    [InlineData(501)]
    [InlineData(-501)]
    [InlineData(1000)]
    [InlineData(-1000)]
    public void SerializeInt16_OutOfRange_ThrowsException(int value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => RoombaControl.SerializeInt16(value));
    }
}
