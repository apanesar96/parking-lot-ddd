namespace ParkingLot;

public class ParkingLot(int capacity)
{
    public string Park()
    {
        if (capacity == 0)
        {
            return "No capacity";
        }
        return "Ticket";
    }
}