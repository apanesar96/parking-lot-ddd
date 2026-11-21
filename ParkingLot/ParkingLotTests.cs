using AwesomeAssertions;
using static ParkingLot.ParkingResult;

namespace ParkingLot;

public class ParkingLotTests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void GivenAParkingLotWithNoCapacity_ReturnsNoCapacity()
    {
        var parkingLot = new ParkingLot(0);
        var result = parkingLot.Park();
        result.Should().Be(NoCapacity);
    }

    [Test]
    public void GivenAParkingLotWithOneCapacity_ReturnsTicket()
    {
        var parkingLot = new ParkingLot(1);
        var result = parkingLot.Park();
        result.Should().Be(Ticket);
    }
}