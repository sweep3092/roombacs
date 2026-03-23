using NSubstitute;
using Xunit;

namespace Roombacs.Tests;

public class LifecycleTests
{
    [Fact]
    public void Constructor_OpensPort()
    {
        var port = Substitute.For<ISerialPort>();

        _ = new RoombaControl(port);

        port.Received(1).Open();
    }

    [Fact]
    public void Constructor_NullPort_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new RoombaControl((ISerialPort)null!));
    }

    [Fact]
    public void Dispose_ClosesAndDisposesPort()
    {
        var port = Substitute.For<ISerialPort>();
        var sut = new RoombaControl(port);

        sut.Dispose();

        port.Received(1).Close();
        port.Received(1).Dispose();
    }

    [Fact]
    public void Dispose_SendsStopAndPowerCommands()
    {
        var port = Substitute.For<ISerialPort>();
        var sut = new RoombaControl(port);
        port.ClearReceivedCalls();

        sut.Dispose();

        // Should send Stop (Drive with zeros) then Power
        Received.InOrder(() =>
        {
            port.Write(Arg.Is<byte[]>(b => b[0] == OIOpCode.Drive), 0, 5);
            port.Write(Arg.Is<byte[]>(b => b[0] == OIOpCode.Power), 0, 1);
        });
    }
}
