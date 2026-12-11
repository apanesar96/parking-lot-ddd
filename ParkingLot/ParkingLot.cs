namespace ParkingLot;

public class ParkingLot
{
    private readonly Dictionary<ParkingSpaceId, ParkingStatus> _parkingSpaceLookup;

    public ParkingLot(List<ParkingSpaceId> spaceIds) =>
        _parkingSpaceLookup = spaceIds.ToDictionary(k => k, v => ParkingStatus.Free);

    public ParkingOutcome Park()
    {
        var spaceId = _parkingSpaceLookup
            .FirstOrDefault(x => x.Value == ParkingStatus.Free)
            .Key;

        if (spaceId is null)
        {
            return new ParkingOutcome.ParkingLotFull();
        }
        
        _parkingSpaceLookup[spaceId] = ParkingStatus.Occupied;


        return new ParkingOutcome.TicketIssued(new Ticket(spaceId));
    }
}

public record ParkingSpaceId(Guid Id);

public record Ticket(ParkingSpaceId SpaceId);

public abstract record ParkingOutcome
{
    public record TicketIssued(Ticket Ticket) : ParkingOutcome;

    public record ParkingLotFull : ParkingOutcome;
}

internal enum ParkingStatus
{
    Free = 0,
    Occupied = 1,
}