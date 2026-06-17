using CarParkApi.ConfigurationDataProvider;
using CarParkApi.Data;
using Microsoft.EntityFrameworkCore;

namespace CarParkApiUnitTests.Helpers
{
	public static class DbContextHelper
	{
		public static AppDbContext CreateAppDbContext(IConfigurationDataProvider configuration, bool seedDatabase = false)
		{
			var options = new DbContextOptionsBuilder<AppDbContext>()
				.UseInMemoryDatabase(Guid.NewGuid().ToString())
				.Options;

			var db = new AppDbContext(options);

			if (seedDatabase)
			{
				DatabaseSeeder.Seed(db, configuration);
			}

			return db;
		}
	}
}
