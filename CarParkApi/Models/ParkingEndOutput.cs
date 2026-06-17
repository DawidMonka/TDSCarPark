namespace CarParkApi.Models
{
	public class ParkingEndOutput
	{
		public string VehicleReg { get; set; }
		public double VehicleCharge { get; set; }
		public DateTime TimeIn { get; set; }
		public DateTime TimeOut { get; set; }
	}
}
