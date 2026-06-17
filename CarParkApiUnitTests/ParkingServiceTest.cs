using CarParkApi.Services.ParkingService;
using CarParkApiUnitTests.Helpers;

namespace CarParkApiUnitTests
{
	public class ParkingServiceTest
	{
		[Fact]
		public void StartParking_SpaceAvailable_ShouldOccupySpace()
		{
			var configurationDataProvider = new FakeConfigurationDataProvider();

			using var db = DbContextHelper.CreateAppDbContext(configurationDataProvider, seedDatabase: true);

			var service = new ParkingService(db, configurationDataProvider);

			var timeIn = new DateTime(2026, 6, 17, 10, 0, 0);

			var result = service.StartParking(1, "XYZ123", timeIn);

			Assert.NotNull(result);
			Assert.Equal("XYZ123", result.VehicleReg);
			Assert.Equal(1, result.SpaceId);
			Assert.Equal(timeIn, result.TimeIn);
		}

		[Fact]
		public void StartParking_WhenNoSpaceAvailable_ShouldReturnNull()
		{
			var configurationDataProvider = new FakeConfigurationDataProvider();

			using var db = DbContextHelper.CreateAppDbContext(configurationDataProvider, seedDatabase: true);

			var service = new ParkingService(db, configurationDataProvider);

			service.StartParking(1, "XYZ678", DateTime.Now);
			service.StartParking(1, "WER456", DateTime.Now);

			var result = service.StartParking(1, "XYZ123", DateTime.Now);
			Assert.Null(result);
		}

		[Fact]
		public void EndParking_WhenVehicleRegExists_ShouldReleaseSpace()
		{
			var configurationDataProvider = new FakeConfigurationDataProvider();

			using var db = DbContextHelper.CreateAppDbContext(configurationDataProvider, seedDatabase: true);

			var service = new ParkingService(db, configurationDataProvider);

			var timeIn = new DateTime(2026, 6, 17, 10, 0, 0);
			var timeOut = new DateTime(2026, 6, 17, 12, 20, 0);

			service.StartParking(1, "XYZ678", timeIn);
			service.StartParking(1, "WER456", DateTime.Now);

			var result = service.EndParking("XYZ678", timeOut);
			Assert.NotNull(result);
			Assert.Equal(378.0, result.VehicleCharge);
			Assert.Equal(timeIn, result.TimeIn);
			Assert.Equal("XYZ678", result.VehicleReg);
		}

		[Fact]
		public void EndParking_WhenVehicleRegNotExist_ShouldReturnNull()
		{
			var configurationDataProvider = new FakeConfigurationDataProvider();

			using var db = DbContextHelper.CreateAppDbContext(configurationDataProvider, seedDatabase: true);

			var service = new ParkingService(db, configurationDataProvider);

			service.StartParking(1, "XYZ678", DateTime.Now);
			service.StartParking(1, "WER456", DateTime.Now);

			var result = service.EndParking("XYZ123", DateTime.Now);
			Assert.Null(result);
		}
	}
}