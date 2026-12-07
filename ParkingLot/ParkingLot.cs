namespace ParkingLot;

public class ParkingLot
{
    private readonly Dictionary<ParkingSpaceId, ParkingStatus> _parkingSpaceLookup;

    public ParkingLot(List<ParkingSpaceId> spaceIds) => 
        _parkingSpaceLookup = spaceIds.ToDictionary(k => k, v => ParkingStatus.Free);

    public ParkingOutcome Park()
    {
        if (_parkingSpaceLookup.All(x => x.Value == ParkingStatus.Occupied))
        {
            return new ParkingOutcome.ParkingLotFull();
        }
        var spaceId = _parkingSpaceLookup
            .FirstOrDefault(x => x.Value == ParkingStatus.Free)
            .Key;

        if (spaceId is not null)
        {
            _parkingSpaceLookup[spaceId] = ParkingStatus.Occupied;
        }
        
        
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