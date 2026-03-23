using NSubstitute;
using Xunit;

namespace Roombacs.Tests;

public class ValidationTests
{
    private readonly ISerialPort _port;
    private readonly RoombaControl _sut;

    public ValidationTests()
    {
        _port = Substitute.For<ISerialPort>();
        _sut = new RoombaControl(_port);
    }

    [Fact]
    public void GoAhead_Speed501_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _sut.GoAhead(501));
    }

    [Fact]
    public void GoAhead_NegativeSpeed_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _sut.GoAhead(-1));
    }

    [Fact]
    public void GoBack_Speed501_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _sut.GoBack(501));
    }

    [Fact]
    public void GoBack_NegativeSpeed_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _sut.GoBack(-1));
    }

    [Fact]
    public void DefineSong_InvalidSongNumber_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _sut.DefineSong(4, new (byte, byte)[] { (60, 32) }));
    }

    [Fact]
    public void DefineSong_EmptyNotes_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _sut.DefineSong(0, Array.Empty<(byte, byte)>()));
    }

    [Fact]
    public void DefineSong_TooManyNotes_ThrowsException()
    {
        var notes = new (byte, byte)[17];
        Assert.Throws<ArgumentOutOfRangeException>(() => _sut.DefineSong(0, notes));
    }

    [Fact]
    public void PlaySong_InvalidSongNumber_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _sut.PlaySong(4));
    }

    [Fact]
    public void PwmMotors_MainBrushOutOfRange_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _sut.PwmMotors(128, 0, 0));
    }

    [Fact]
    public void PwmMotors_VacuumOutOfRange_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _sut.PwmMotors(0, 0, 128));
    }

    [Fact]
    public void SetDayTime_InvalidDay_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _sut.SetDayTime(7, 0, 0));
    }

    [Fact]
    public void SetDayTime_InvalidHour_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _sut.SetDayTime(0, 24, 0));
    }

    [Fact]
    public void SetDayTime_InvalidMinute_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _sut.SetDayTime(0, 0, 60));
    }

    [Fact]
    public void QueryList_EmptyPacketIds_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _sut.QueryList());
    }

    [Fact]
    public void Drive_WrongByteLength_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() => _sut.Drive(new byte[] { 1, 2, 3 }));
    }

    [Fact]
    public void DriveDirect_WrongByteLength_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() => _sut.DriveDirect(new byte[] { 1, 2, 3 }));
    }
}
