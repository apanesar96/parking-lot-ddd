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
        var result = parkingLot.Park(VehicleType.Car);
        result.Should().Be(new ParkingOutcome.NotCompatible());
    }

    [Test]
    public void GivenAParkingLotWithOneCapacity_ReturnsTicket()
    {
        var parkingLot = new ParkingLot([new ParkingSpace(new ParkingSpaceId(Guid.NewGuid()), VehicleType.Car)]);
        var result = parkingLot.Park(VehicleType.Car);
        result.Should().BeOfType<ParkingOutcome.TicketIssued>();
    }

    [Test]
    public void GivenAParkingLotWithOneCapacity_WhenParkIsCalledTwice_ReturnsNoCapacity()
    {
        var parkingLot = new ParkingLot([new ParkingSpace(new ParkingSpaceId(Guid.NewGuid()), VehicleType.Car)]);
        
        parkingLot.Park(VehicleType.Car);
        var result = parkingLot.Park(VehicleType.Car);
        
        result.Should().Be(new ParkingOutcome.NotCompatible());
    }

    [Test]
    public void GivenAParkingLotWithOneCapacity_WhenParkReturnsTicket_ItHasTheAssociatedParkingSpace()
    {
        var spaceId = new ParkingSpaceId(Guid.NewGuid());
        var parkingLot = new ParkingLot([new ParkingSpace(spaceId,  VehicleType.Car)]);
        
        var result = parkingLot.Park(VehicleType.Car);

        result.Should().Be(new ParkingOutcome.TicketIssued(new Ticket(spaceId)));       
    }

    [Test]
    public void GivenTwoSpaces_WhenTwoTicketsAreIssued_TheyReferToDifferentSpaces()
    {
        var spaceIdOne = new ParkingSpaceId(Guid.NewGuid());
        var spaceIdTwo = new ParkingSpaceId(Guid.NewGuid());
        var parkingLot = new ParkingLot([new ParkingSpace(spaceIdOne, VehicleType.Car), new ParkingSpace(spaceIdTwo, VehicleType.Car)]);

        var first = parkingLot.Park(VehicleType.Car).Should().BeOfType<ParkingOutcome.TicketIssued>().Subject;
        var second = parkingLot.Park(VehicleType.Car).Should().BeOfType<ParkingOutcome.TicketIssued>().Subject;

        first.Ticket.SpaceId.Should().Be(spaceIdOne);
        second.Ticket.SpaceId.Should().Be(spaceIdTwo);
    }

    [Test]
    public void GivenAVehicleTypeOfTruck_WhenAParkingSpaceIsAssignedADifferentVehicleType_ParkingLotIFull()
    {
        var car = VehicleType.Car;
        var parkingSpace = new ParkingSpace(new ParkingSpaceId(Guid.NewGuid()), car);
        var parkingLot = new ParkingLot([parkingSpace]);

        var result = parkingLot.Park(VehicleType.Truck);
        
        result.Should().BeOfType<ParkingOutcome.NotCompatible>();
    }

    [Test]
    public void GivenAVehicleIsParked_WhenGoingToExitWithTicket_TheParkingSpaceIsAvailable()
    {
        var car = VehicleType.Car;
        var parkingSpace = new ParkingSpace(new ParkingSpaceId(Guid.NewGuid()), car);
        var parkingLot = new ParkingLot([parkingSpace]);

        var result = parkingLot.Park(car);
        var ticket = result.As<ParkingOutcome.TicketIssued>().Ticket;
        
        parkingLot.Exit(ticket).Should().BeOfType<ExitOutcome.Exited>();
        parkingLot.Park(car).Should().BeOfType<ParkingOutcome.TicketIssued>();
    }

    [Test]
    public void GivenAVehicleHasExited_WhenTryingToReEnter_TicketIsRejected()
    {
        var car = VehicleType.Car;
        var parkingSpace = new ParkingSpace(new ParkingSpaceId(Guid.NewGuid()), car);
        var parkingLot = new ParkingLot([parkingSpace]);
        
        var result = parkingLot.Park(car);
        var ticket = result.As<ParkingOutcome.TicketIssued>().Ticket;
        
        parkingLot.Exit(ticket);
        parkingLot.Exit(ticket).Should().BeOfType<ExitOutcome.TicketRejected>();
    }
    
}

public enum VehicleType
{
    Car = 0,
    Truck = 1
        
}