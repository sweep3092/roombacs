using NSubstitute;
using Xunit;

namespace Roombacs.Tests;

public class SensorTests
{
    private readonly ISerialPort _port;
    private readonly RoombaControl _sut;

    public SensorTests()
    {
        _port = Substitute.For<ISerialPort>();
        _sut = new RoombaControl(_port);
    }

    [Fact]
    public void GetOIMode_ReturnsCorrectMode()
    {
        _port.ReadByte().Returns(2); // Safe mode

        var result = _sut.GetOIMode();

        Assert.Equal(OIMode.Safe, result);
        _port.Received(1).Write(
            Arg.Is<byte[]>(b => b[0] == OIOpCode.Sensors && b[1] == SensorPacketId.OIMode),
            0, 2);
    }

    [Fact]
    public void GetBatteryCharge_ParsesTwoBytesCorrectly()
    {
        // 2600 mAh = 0x0A28 -> high=0x0A, low=0x28
        _port.ReadByte().Returns(0x0A, 0x28);

        int result = _sut.GetBatteryCharge();

        Assert.Equal(2600, result);
    }

    [Fact]
    public void GetBatteryCapacity_ParsesTwoBytesCorrectly()
    {
        // 3000 mAh = 0x0BB8 -> high=0x0B, low=0xB8
        _port.ReadByte().Returns(0x0B, 0xB8);

        int result = _sut.GetBatteryCapacity();

        Assert.Equal(3000, result);
    }

    [Fact]
    public void GetBatteryPercentage_CalculatesCorrectly()
    {
        // First call: GetBatteryCharge -> sensor query + 2 byte read (1500 = 0x05DC)
        // Second call: GetBatteryCapacity -> sensor query + 2 byte read (3000 = 0x0BB8)
        _port.ReadByte().Returns(0x05, 0xDC, 0x0B, 0xB8);

        float result = _sut.GetBatteryPercentage();

        Assert.Equal(50f, result, 0.1f);
    }

    [Fact]
    public void GetBatteryCharge_HandlesSmallValues()
    {
        // Value 10 = 0x000A -> high=0x00, low=0x0A
        // This tests the bug fix for hex string concatenation
        _port.ReadByte().Returns(0x00, 0x0A);

        int result = _sut.GetBatteryCharge();

        Assert.Equal(10, result);
    }

    [Fact]
    public void GetWall_ReturnsTrueWhenDetected()
    {
        _port.ReadByte().Returns(1);
        Assert.True(_sut.GetWall());
    }

    [Fact]
    public void GetWall_ReturnsFalseWhenNotDetected()
    {
        _port.ReadByte().Returns(0);
        Assert.False(_sut.GetWall());
    }

    [Fact]
    public void GetCliffLeft_ReturnsBool()
    {
        _port.ReadByte().Returns(1);
        Assert.True(_sut.GetCliffLeft());
    }

    [Fact]
    public void GetCliffFrontLeft_ReturnsBool()
    {
        _port.ReadByte().Returns(0);
        Assert.False(_sut.GetCliffFrontLeft());
    }

    [Fact]
    public void GetCliffFrontRight_ReturnsBool()
    {
        _port.ReadByte().Returns(1);
        Assert.True(_sut.GetCliffFrontRight());
    }

    [Fact]
    public void GetCliffRight_ReturnsBool()
    {
        _port.ReadByte().Returns(0);
        Assert.False(_sut.GetCliffRight());
    }

    [Fact]
    public void GetVirtualWall_ReturnsBool()
    {
        _port.ReadByte().Returns(1);
        Assert.True(_sut.GetVirtualWall());
    }

    [Fact]
    public void GetChargingState_ReturnsValue()
    {
        _port.ReadByte().Returns(2); // Full charging
        Assert.Equal(2, _sut.GetChargingState());
    }

    [Fact]
    public void GetVoltage_ParsesUnsigned16Bit()
    {
        // 16500 mV = 0x4074
        _port.ReadByte().Returns(0x40, 0x74);
        Assert.Equal(16500, _sut.GetVoltage());
    }

    [Fact]
    public void GetCurrent_ParsesSigned16Bit()
    {
        // -500 mA = 0xFE0C
        _port.ReadByte().Returns(0xFE, 0x0C);
        Assert.Equal(-500, _sut.GetCurrent());
    }

    [Fact]
    public void GetTemperature_ParsesSignedByte()
    {
        // 25°C
        _port.ReadByte().Returns(25);
        Assert.Equal(25, _sut.GetTemperature());
    }

    [Fact]
    public void GetTemperature_ParsesNegativeValue()
    {
        // -5°C = 0xFB (251 unsigned)
        _port.ReadByte().Returns(0xFB);
        Assert.Equal(-5, _sut.GetTemperature());
    }

    [Fact]
    public void GetDistance_ParsesSigned16Bit()
    {
        // -100 mm = 0xFF9C
        _port.ReadByte().Returns(0xFF, 0x9C);
        Assert.Equal(-100, _sut.GetDistance());
    }

    [Fact]
    public void GetAngle_ParsesSigned16Bit()
    {
        // 45 degrees = 0x002D
        _port.ReadByte().Returns(0x00, 0x2D);
        Assert.Equal(45, _sut.GetAngle());
    }

    [Fact]
    public void GetBumpsAndWheelDrops_ReturnsBitmask()
    {
        _port.ReadByte().Returns(0x03); // both bumpers
        Assert.Equal(0x03, _sut.GetBumpsAndWheelDrops());
    }

    [Fact]
    public void QueryList_SendsCorrectCommandAndReadsResponse()
    {
        // Query battery charge (2 bytes) and temperature (1 byte)
        _port.ReadByte().Returns(0x0A, 0x28, 0x19);

        byte[] result = _sut.QueryList(SensorPacketId.BatteryCharge, SensorPacketId.Temperature);

        Assert.Equal(3, result.Length);
        Assert.Equal(0x0A, result[0]);
        Assert.Equal(0x28, result[1]);
        Assert.Equal(0x19, result[2]);
    }
}
