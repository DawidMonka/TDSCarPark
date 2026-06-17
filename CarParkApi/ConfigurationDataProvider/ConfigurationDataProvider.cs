using CarParkApi.Constants;
using CarParkApi.Models.Settings;

namespace CarParkApi.ConfigurationDataProvider
{
	public class ConfigurationDataProvider(IConfiguration configuration) : IConfigurationDataProvider
	{
		private readonly IReadOnlyList<Inventory> _inventory = (configuration
				.GetSection(Section.Inventory)
				.Get<List<Inventory>>() ?? throw new InvalidOperationException("Missing configuration for Inventory"))
			.ToList();

		private readonly AdditionalCharge _additionalCharge = configuration
			.GetSection(Section.AdditionalCharge)
			.Get<AdditionalCharge>() ?? throw new InvalidOperationException("Missing configuration for AdditionalCharge");

		public IReadOnlyList<Inventory> GetInventory()
		{
			return _inventory;
		}

		public AdditionalCharge GetAdditionalCharge()
		{
			return _additionalCharge;
		}
	}
}
