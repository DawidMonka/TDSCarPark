using CarParkApi.ConfigurationDataProvider;
using CarParkApi.Data;
using CarParkApi.Models;

namespace CarParkApi.Services.ParkingService
{
	public class ParkingService(AppDbContext db, IConfigurationDataProvider configurationDataProvider)
		: IParkingService
	{
		public ParkingStartOutput? StartParking(int vehicleType, string vehicleReg, DateTime timeIn)
		{
			var isAlreadyParked = 
				db.ParkingSpaces.FirstOrDefault(x => x.VehicleReg == vehicleReg);
			if (isAlreadyParked != null)
			{
				throw new InvalidOperationException(
					$"Vehicle with registration no: {vehicleReg} already parked");
			}

			var parkingSpace = db.ParkingSpaces.FirstOrDefault(x => !x.Occupied && x.VehicleType == vehicleType);
			if (parkingSpace is null)
				return null;

			parkingSpace.Occupied = true;
			parkingSpace.VehicleReg = vehicleReg;
			parkingSpace.StartTime = timeIn;

			db.SaveChanges();

			return new ParkingStartOutput
			{
				VehicleReg = parkingSpace.VehicleReg,
				SpaceId = parkingSpace.Id,
				TimeIn = parkingSpace.StartTime
			};
		}

		public ParkingEndOutput? EndParking(string vehicleReg, DateTime timeOut)
		{
			var parkingSpace = db.ParkingSpaces.FirstOrDefault(x => x.VehicleReg == vehicleReg);
			if (parkingSpace is null)
				return null;

			parkingSpace.EndTime = timeOut;

			var charge = CalculateVehicleCharge(parkingSpace);
			
			var result = new ParkingEndOutput
			{
				VehicleReg = parkingSpace.VehicleReg,
				VehicleCharge = charge,
				TimeIn = parkingSpace.StartTime,
				TimeOut = timeOut
			};

			parkingSpace.Occupied = false;
			parkingSpace.VehicleReg = string.Empty;
			parkingSpace.StartTime = DateTime.MinValue;
			parkingSpace.EndTime = DateTime.MinValue;

			db.SaveChanges();

			return result;
		}

		public int GetOccupiedSpaces()
		{
			return db.ParkingSpaces.Count(x => x.Occupied);
		}

		public int GetAvailableSpaces()
		{
			return db.ParkingSpaces.Count(x => !x.Occupied);
		}

		private double CalculateVehicleCharge(ParkingSpace parkingSpace)
		{
			var vehicleTypeRate = configurationDataProvider
				.GetInventory().FirstOrDefault(x => x.VehicleType == parkingSpace.VehicleType);
			if (vehicleTypeRate is null)
			{
				throw new InvalidOperationException(
					$"Missing vehicle rate for vehicle type: {parkingSpace.VehicleType}");
			}

			var rate = vehicleTypeRate.Rate;
			var parkingTimeMinutes = (parkingSpace.EndTime - parkingSpace.StartTime).TotalMinutes;

			var additionalCharge = configurationDataProvider.GetAdditionalCharge();
			if (additionalCharge is null)
			{
				return parkingTimeMinutes * rate;
			}

			var additionalFee = (int)(parkingTimeMinutes / additionalCharge.TimeSpanMinutes) * additionalCharge.Rate;

			return parkingTimeMinutes * rate + additionalFee;
		}
	}
}
