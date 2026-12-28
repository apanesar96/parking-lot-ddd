namespace ParkingLot;

public class ParkingSpace(ParkingSpaceId parkingSpaceId, VehicleType compatibleVehicle)
{
    
    public ParkingSpaceId ParkingSpaceId { get; } = parkingSpaceId;

    public bool IsCompatible(VehicleType vehicle) => vehicle == compatibleVehicle;
}