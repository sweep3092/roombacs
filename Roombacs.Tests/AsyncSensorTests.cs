using NSubstitute;
using Xunit;

namespace Roombacs.Tests;

public class AsyncSensorTests
{
    private readonly ISerialPort _port;
    private readonly RoombaControl _sut;

    public AsyncSensorTests()
    {
        _port = Substitute.For<ISerialPort>();
        _sut = new RoombaControl(_port);
    }

    [Fact]
    public async Task GetOIModeAsync_ReturnsCorrectMode()
    {
        _port.ReadByteAsync(Arg.Any<CancellationToken>()).Returns(2);

        var result = await _sut.GetOIModeAsync();

        Assert.Equal(OIMode.Safe, result);
    }

    [Fact]
    public async Task GetBatteryChargeAsync_ParsesTwoBytesCorrectly()
    {
        // 2600 mAh = 0x0A28
        _port.ReadByteAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(0x0A), Task.FromResult(0x28));

        int result = await _sut.GetBatteryChargeAsync();

        Assert.Equal(2600, result);
    }

    [Fact]
    public async Task GetBatteryCapacityAsync_ParsesTwoBytesCorrectly()
    {
        // 3000 mAh = 0x0BB8
        _port.ReadByteAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(0x0B), Task.FromResult(0xB8));

        int result = await _sut.GetBatteryCapacityAsync();

        Assert.Equal(3000, result);
    }

    [Fact]
    public async Task GetVoltageAsync_ParsesUnsigned16Bit()
    {
        // 16500 mV = 0x4074
        _port.ReadByteAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(0x40), Task.FromResult(0x74));

        int result = await _sut.GetVoltageAsync();

        Assert.Equal(16500, result);
    }

    [Fact]
    public async Task GetCurrentAsync_ParsesSigned16Bit()
    {
        // -500 mA = 0xFE0C
        _port.ReadByteAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(0xFE), Task.FromResult(0x0C));

        int result = await _sut.GetCurrentAsync();

        Assert.Equal(-500, result);
    }

    [Fact]
    public async Task GetTemperatureAsync_ParsesSignedByte()
    {
        _port.ReadByteAsync(Arg.Any<CancellationToken>()).Returns(25);

        int result = await _sut.GetTemperatureAsync();

        Assert.Equal(25, result);
    }

    [Fact]
    public async Task TurnInPlaceAsync_CanBeCancelled()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAsync<TaskCanceledException>(
            () => _sut.TurnInPlaceAsync(cts.Token));
    }
}
