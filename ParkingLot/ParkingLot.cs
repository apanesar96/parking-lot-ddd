using System.Xml.Schema;

namespace ParkingLot;

public class ParkingLot(List<ParkingSpace> parkingSpaces)
{
    private readonly List<Ticket> _ticketsIssued = [];

    public ParkingOutcome Park(VehicleType vehicle)
    {
        var availableParkingSpace = parkingSpaces
            .Where(x => x.IsCompatible(vehicle))
            .FirstOrDefault(GetAvailableParkingSpace);

        if (availableParkingSpace is null)
        {
            return new ParkingOutcome.NotCompatible();
        }

        var ticket = new Ticket(availableParkingSpace.ParkingSpaceId);  
        _ticketsIssued.Add(ticket);

        return new ParkingOutcome.TicketIssued(ticket);
    }

    private bool GetAvailableParkingSpace(ParkingSpace parkingSpace) =>
        !_ticketsIssued
            .Where(y => !y.Exited)
            .Select(z => z.SpaceId)
            .Contains(parkingSpace.ParkingSpaceId);

    public ExitOutcome Exit(Ticket ticket)
    {
        var ticketToRemove = _ticketsIssued.First(x => x.SpaceId == ticket.SpaceId);
        if (ticketToRemove.Exited)
        {
            return new ExitOutcome.TicketRejected();
        }
        ticket.Exited = true;
        return new ExitOutcome.Exited();
    }
}

public record ParkingSpaceId(Guid Id);

public record Ticket(ParkingSpaceId SpaceId)
{
    public bool Exited { get; set; } = false;
}

public abstract record ParkingOutcome
{
       
    public record TicketIssued(Ticket Ticket) : ParkingOutcome;

    public record NotCompatible : ParkingOutcome;
}

public abstract record ExitOutcome
{
    public record Exited : ExitOutcome;

    public record TicketRejected : ExitOutcome;
}

public enum ParkingStatus
{
    Free = 0,
    Occupied = 1,
}