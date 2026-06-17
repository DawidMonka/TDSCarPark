using CarParkApi.ConfigurationDataProvider;
using CarParkApi.Models.Settings;

namespace CarParkApiUnitTests.Helpers
{
	public class FakeConfigurationDataProvider : IConfigurationDataProvider
	{
		public IReadOnlyList<Inventory> GetInventory()
		{
			return new List<Inventory>
			{
				new()
				{
					Number = 2,
					VehicleType = 1,
					Rate = 2.5
				}
			};
		}

		public AdditionalCharge GetAdditionalCharge()
		{
			return new AdditionalCharge
			{
				TimeSpanMinutes = 5,
				Rate = 1
			};
		}
	}
}
