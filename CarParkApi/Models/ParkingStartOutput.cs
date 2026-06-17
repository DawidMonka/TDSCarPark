namespace CarParkApi.Models
{
	public class ParkingStartOutput
	{
		public string VehicleReg { get; set; }
		public int SpaceId { get; set; }
		public DateTime TimeIn { get; set; }
	}
}
