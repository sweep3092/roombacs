using NSubstitute;
using Xunit;

namespace Roombacs.Tests;

public class CommandTests
{
    private readonly ISerialPort _port;
    private readonly RoombaControl _sut;

    public CommandTests()
    {
        _port = Substitute.For<ISerialPort>();
        _sut = new RoombaControl(_port);
    }

    [Fact]
    public void Start_SendsOpCode128()
    {
        _port.ClearReceivedCalls();
        _sut.Start();
        _port.Received(1).Write(
            Arg.Is<byte[]>(b => b.Length == 1 && b[0] == OIOpCode.Start),
            0, 1);
    }

    [Fact]
    public void Power_SendsOpCode133()
    {
        _port.ClearReceivedCalls();
        _sut.Power();
        _port.Received(1).Write(
            Arg.Is<byte[]>(b => b.Length == 1 && b[0] == OIOpCode.Power),
            0, 1);
    }

    [Fact]
    public void Clean_SendsOpCode135()
    {
        _port.ClearReceivedCalls();
        _sut.Clean();
        _port.Received(1).Write(
            Arg.Is<byte[]>(b => b[0] == OIOpCode.Clean),
            0, 1);
    }

    [Fact]
    public void Max_SendsOpCode136()
    {
        _port.ClearReceivedCalls();
        _sut.Max();
        _port.Received(1).Write(
            Arg.Is<byte[]>(b => b[0] == OIOpCode.Max),
            0, 1);
    }

    [Fact]
    public void Spot_SendsOpCode134()
    {
        _port.ClearReceivedCalls();
        _sut.Spot();
        _port.Received(1).Write(
            Arg.Is<byte[]>(b => b[0] == OIOpCode.Spot),
            0, 1);
    }

    [Fact]
    public void SeekDock_SendsOpCode143()
    {
        _port.ClearReceivedCalls();
        _sut.SeekDock();
        _port.Received(1).Write(
            Arg.Is<byte[]>(b => b[0] == OIOpCode.SeekDock),
            0, 1);
    }

    [Fact]
    public void SetOIMode_Safe_SendsOpCode131()
    {
        _port.ClearReceivedCalls();
        _sut.SetOIMode(OIMode.Safe);
        _port.Received(1).Write(
            Arg.Is<byte[]>(b => b[0] == OIOpCode.Safe),
            0, 1);
    }

    [Fact]
    public void SetOIMode_Full_SendsOpCode132()
    {
        _port.ClearReceivedCalls();
        _sut.SetOIMode(OIMode.Full);
        _port.Received(1).Write(
            Arg.Is<byte[]>(b => b[0] == OIOpCode.Full),
            0, 1);
    }

    [Fact]
    public void SetOIMode_Passive_SendsStartCommand()
    {
        _port.ClearReceivedCalls();
        _sut.SetOIMode(OIMode.Passive);
        _port.Received(1).Write(
            Arg.Is<byte[]>(b => b[0] == OIOpCode.Start),
            0, 1);
    }

    [Fact]
    public void SetOIMode_Off_SendsPowerCommand()
    {
        _port.ClearReceivedCalls();
        _sut.SetOIMode(OIMode.Off);
        _port.Received(1).Write(
            Arg.Is<byte[]>(b => b[0] == OIOpCode.Power),
            0, 1);
    }

    [Fact]
    public void SetOIMode_InvalidValue_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _sut.SetOIMode((OIMode)99));
    }

    [Fact]
    public void GoAhead_SendsDriveCommandWithCorrectVelocity()
    {
        _port.ClearReceivedCalls();
        _sut.GoAhead(300);

        // 300 = 0x012C -> high=0x01, low=0x2C
        // Drive: [137, 0x01, 0x2C, 100, 0]
        _port.Received(1).Write(
            Arg.Is<byte[]>(b =>
                b.Length == 5 &&
                b[0] == OIOpCode.Drive &&
                b[1] == 0x01 && b[2] == 0x2C &&
                b[3] == 100 && b[4] == 0),
            0, 5);
    }

    [Fact]
    public void GoBack_SendsDriveCommandWithNegativeVelocity()
    {
        _port.ClearReceivedCalls();
        _sut.GoBack(300);

        // -300 = 0xFED4 -> high=0xFE, low=0xD4
        _port.Received(1).Write(
            Arg.Is<byte[]>(b =>
                b.Length == 5 &&
                b[0] == OIOpCode.Drive &&
                b[1] == 0xFE && b[2] == 0xD4),
            0, 5);
    }

    [Fact]
    public void Stop_SendsZeroVelocityAndRadius()
    {
        _port.ClearReceivedCalls();
        _sut.Stop();

        _port.Received(1).Write(
            Arg.Is<byte[]>(b =>
                b.Length == 5 &&
                b[0] == OIOpCode.Drive &&
                b[1] == 0 && b[2] == 0 &&
                b[3] == 0 && b[4] == 0),
            0, 5);
    }

    [Fact]
    public void TurnRight_SendsDriveDirectWithOppositeVelocities()
    {
        _port.ClearReceivedCalls();
        _sut.TurnRight(200);

        // Right: -200 (0xFF38), Left: 200 (0x00C8)
        // DriveDirect: [145, rightHigh, rightLow, leftHigh, leftLow]
        _port.Received(1).Write(
            Arg.Is<byte[]>(b =>
                b.Length == 5 &&
                b[0] == OIOpCode.DriveDirect &&
                b[1] == 0xFF && b[2] == 0x38 &&
                b[3] == 0x00 && b[4] == 0xC8),
            0, 5);
    }

    [Fact]
    public void TurnLeft_SendsDriveDirectWithOppositeVelocities()
    {
        _port.ClearReceivedCalls();
        _sut.TurnLeft(200);

        // Right: 200 (0x00C8), Left: -200 (0xFF38)
        _port.Received(1).Write(
            Arg.Is<byte[]>(b =>
                b.Length == 5 &&
                b[0] == OIOpCode.DriveDirect &&
                b[1] == 0x00 && b[2] == 0xC8 &&
                b[3] == 0xFF && b[4] == 0x38),
            0, 5);
    }

    [Fact]
    public void Led_SendsOpCode139WithColorAndIntensity()
    {
        _port.ClearReceivedCalls();
        _sut.Led(128, 64);

        _port.Received(1).Write(
            Arg.Is<byte[]>(b =>
                b.Length == 4 &&
                b[0] == OIOpCode.Leds &&
                b[1] == 0 &&
                b[2] == 128 &&
                b[3] == 64),
            0, 4);
    }

    [Fact]
    public void Motors_SendsCorrectBitmask()
    {
        _port.ClearReceivedCalls();
        _sut.Motors(mainBrush: true, vacuum: true, sideBrush: false);

        // mainBrush=0x04, vacuum=0x02 -> 0x06
        _port.Received(1).Write(
            Arg.Is<byte[]>(b =>
                b.Length == 2 &&
                b[0] == OIOpCode.Motors &&
                b[1] == 0x06),
            0, 2);
    }

    [Fact]
    public void Motors_AllOn_SendsBitmask7()
    {
        _port.ClearReceivedCalls();
        _sut.Motors(mainBrush: true, vacuum: true, sideBrush: true);

        _port.Received(1).Write(
            Arg.Is<byte[]>(b =>
                b[0] == OIOpCode.Motors && b[1] == 0x07),
            0, 2);
    }

    [Fact]
    public void DefineSong_SendsCorrectBytes()
    {
        _port.ClearReceivedCalls();
        var notes = new (byte, byte)[] { (60, 32), (64, 32) };
        _sut.DefineSong(0, notes);

        // [140, 0, 2, 60, 32, 64, 32]
        _port.Received(1).Write(
            Arg.Is<byte[]>(b =>
                b.Length == 7 &&
                b[0] == OIOpCode.Song &&
                b[1] == 0 && b[2] == 2 &&
                b[3] == 60 && b[4] == 32 &&
                b[5] == 64 && b[6] == 32),
            0, 7);
    }

    [Fact]
    public void PlaySong_SendsOpCode141WithSongNumber()
    {
        _port.ClearReceivedCalls();
        _sut.PlaySong(2);

        _port.Received(1).Write(
            Arg.Is<byte[]>(b =>
                b[0] == OIOpCode.Play && b[1] == 2),
            0, 2);
    }

    [Fact]
    public void Buttons_SendsOpCode165WithBitmask()
    {
        _port.ClearReceivedCalls();
        _sut.Buttons(0x04);

        _port.Received(1).Write(
            Arg.Is<byte[]>(b =>
                b[0] == OIOpCode.Buttons && b[1] == 0x04),
            0, 2);
    }

    [Fact]
    public void SetDayTime_SendsCorrectBytes()
    {
        _port.ClearReceivedCalls();
        _sut.SetDayTime(3, 14, 30);

        _port.Received(1).Write(
            Arg.Is<byte[]>(b =>
                b.Length == 4 &&
                b[0] == OIOpCode.SetDayTime &&
                b[1] == 3 && b[2] == 14 && b[3] == 30),
            0, 4);
    }
}
