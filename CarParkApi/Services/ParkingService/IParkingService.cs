using CarParkApi.Models;

namespace CarParkApi.Services.ParkingService
{
	public interface IParkingService
	{
		ParkingStartOutput? StartParking(int vehicleType, string vehicleReg, DateTime timeIn);
		ParkingEndOutput? EndParking(string vehicleReg, DateTime timeOut);
		public int GetOccupiedSpaces();
		public int GetAvailableSpaces();
	}
}
