namespace CarParkApi.Models
{
	public class ParkingSpace
	{
		public int Id { get; set; }
		public bool Occupied { get; set; }
		public int VehicleType { get; set; }
		public string VehicleReg { get; set; } = string.Empty;
		public DateTime StartTime { get; set; }
		public DateTime EndTime { get; set; }
	}
}
