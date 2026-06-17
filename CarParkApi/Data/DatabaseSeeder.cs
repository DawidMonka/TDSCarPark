using CarParkApi.ConfigurationDataProvider;
using CarParkApi.Constants;
using CarParkApi.Models;
using CarParkApi.Models.Settings;

namespace CarParkApi.Data
{
	public static class DatabaseSeeder
	{
		public static void Seed(AppDbContext db, IConfigurationDataProvider configuration)
		{
			try
			{
				if (db.ParkingSpaces.Any())
					return;

				var inventory = configuration.GetInventory();

				var nextId = 1;

				var spaces = inventory
					.SelectMany(item => Enumerable.Range(1, item.Number)
						.Select(_ => new ParkingSpace
						{
							Id = nextId++,
							Occupied = false,
							VehicleType = item.VehicleType,
							VehicleReg = string.Empty,
						})).ToList();

				db.ParkingSpaces.AddRange(spaces);
				db.SaveChanges();
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException(
					"Failed to seed database", ex);
			}
		}
	}
}
