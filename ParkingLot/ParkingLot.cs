namespace ParkingLot;

public class ParkingLot(List<ParkingSpace> parkingSpaces)
{
    private readonly List<Ticket> _ticketsIssued = [];

    public ParkingOutcome Park(VehicleType vehicle)
    {
        var availableParkingSpace = parkingSpaces
            .Where(x => x.IsCompatible(vehicle))
            .FirstOrDefault(x => !_ticketsIssued.Select(y => y.SpaceId)
                .Contains(x.ParkingSpaceId));

        if (availableParkingSpace is null)
        {
            return new ParkingOutcome.NotCompatible();
        }

        var ticket = new Ticket(availableParkingSpace.ParkingSpaceId);  
        _ticketsIssued.Add(ticket);

        return new ParkingOutcome.TicketIssued(ticket);
    }
}

public record ParkingSpaceId(Guid Id);

public record Ticket(ParkingSpaceId SpaceId);

public abstract record ParkingOutcome
{
    public record TicketIssued(Ticket Ticket) : ParkingOutcome;

    public record NotCompatible : ParkingOutcome;
}

public enum ParkingStatus
{
    Free = 0,
    Occupied = 1,
}