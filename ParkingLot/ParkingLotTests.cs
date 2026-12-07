using AwesomeAssertions;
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
        var parkingLot = new ParkingLot([]);
        var result = parkingLot.Park();
        result.Should().Be(new ParkingOutcome.ParkingLotFull());
    }

    [Test]
    public void GivenAParkingLotWithOneCapacity_ReturnsTicket()
    {
        var parkingLot = new ParkingLot([new ParkingSpaceId(Guid.NewGuid())]);
        var result = parkingLot.Park();
        result.Should().BeOfType<ParkingOutcome.TicketIssued>();
    }

    [Test]
    public void GivenAParkingLotWithOneCapacity_WhenParkIsCalledTwice_ReturnsNoCapacity()
    {
        var parkingLot = new ParkingLot([new ParkingSpaceId(Guid.NewGuid())]);
        
        parkingLot.Park();
        var result = parkingLot.Park();
        
        result.Should().Be(new ParkingOutcome.ParkingLotFull());
    }

    [Test]
    public void GivenAParkingLotWithOneCapacity_WhenParkReturnsTicket_ItHasTheAssociatedParkingSpace()
    {
        var spaceId = new ParkingSpaceId(Guid.NewGuid());
        var parkingLot = new ParkingLot([spaceId]);
        
        var result = parkingLot.Park();

        result.Should().Be(new ParkingOutcome.TicketIssued(new Ticket(spaceId)));
    }

    [Test]
    public void GivenTwoSpaces_WhenTwoTicketsAreIssued_TheyReferToDifferentSpaces()
    {
        var spaceIdOne = new ParkingSpaceId(Guid.NewGuid());
        var spaceIdTwo = new ParkingSpaceId(Guid.NewGuid());
        var parkingLot = new ParkingLot([spaceIdOne, spaceIdTwo]);

        var first = parkingLot.Park().Should().BeOfType<ParkingOutcome.TicketIssued>().Subject;
        var second = parkingLot.Park().Should().BeOfType<ParkingOutcome.TicketIssued>().Subject;

        first.Ticket.SpaceId.Should().Be(spaceIdOne);
        second.Ticket.SpaceId.Should().Be(spaceIdTwo);
    }
    
}