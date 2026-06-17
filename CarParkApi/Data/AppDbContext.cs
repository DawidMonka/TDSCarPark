using CarParkApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CarParkApi.Data
{
	public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
	{
		public DbSet<ParkingSpace> ParkingSpaces => Set<ParkingSpace>();
	}
}
