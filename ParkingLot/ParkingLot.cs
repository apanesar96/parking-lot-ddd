using static ParkingLot.ParkingResult;

namespace ParkingLot;

public class ParkingLot(int capacity)
{
    public ParkingResult Park()
    {
        if (capacity == 0)
        {
            return NoCapacity;    
        }
        return Ticket;
    }
}

public enum ParkingResult
{
    NoCapacity,
    Ticket
}