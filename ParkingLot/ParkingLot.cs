namespace ParkingLot;

public class ParkingLot(int capacity)
{
    private int _availableSpaces = capacity;
    private ParkingSpaceId? _firstSpaceId;
    private ParkingSpaceId? _secondSpaceId;
    private readonly Dictionary<ParkingSpaceId, ParkingStatus> _parkingSpaceLookup = new();

    public ParkingLot(int capacity, ParkingSpaceId spaceId, ParkingSpaceId spaceIdTwo) : this(capacity)
    {
        _firstSpaceId = spaceId;
        _secondSpaceId = spaceIdTwo;
        var spaceIds = new List<ParkingSpaceId>() { spaceId, spaceIdTwo };
        _parkingSpaceLookup = spaceIds.ToDictionary(k => k, v => ParkingStatus.Free);
    }

    public ParkingOutcome Park()
    {
        if (_availableSpaces == 0)
        {
            return new ParkingOutcome.ParkingLotFull();
        }
        var spaceId = _parkingSpaceLookup
            .FirstOrDefault(x => x.Value == ParkingStatus.Free)
            .Key;

        _availableSpaces -= 1;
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