using CarParkApi.Models.Settings;

namespace CarParkApi.ConfigurationDataProvider
{
	public interface IConfigurationDataProvider
	{
		IReadOnlyList<Inventory> GetInventory();
		AdditionalCharge GetAdditionalCharge();
	}
}
