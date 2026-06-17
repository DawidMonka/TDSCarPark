using CarParkApi.Models;
using CarParkApi.Services.ParkingService;
using Microsoft.AspNetCore.Mvc;

namespace CarParkApi.Controllers
{
	[ApiController]
	public class CarParkController(IParkingService parkingService) : ControllerBase
	{
		[HttpPost]
		[Route("parking")]
		[ProducesResponseType(typeof(ParkingStartOutput), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult StartParking([FromBody] Vehicle vehicle)
		{
			if (vehicle is null || string.IsNullOrWhiteSpace(vehicle.VehicleReg))
			{
				return BadRequest("Vehicle data is required.");
			}

			var result = parkingService.StartParking(vehicle.VehicleType, vehicle.VehicleReg, DateTime.Now);
			if (result == null)
			{
				return NotFound($"No free space available for vehicle type: {vehicle.VehicleType}.");
			}

			return Ok(result);
		}

		[HttpGet]
		[Route("parking")]
		public IActionResult GetCarParkState()
		{
			var free = parkingService.GetAvailableSpaces();
			var occupied = parkingService.GetOccupiedSpaces();

			return Ok(new CarParkState
			{
				Available = free,
				Occupied = occupied
			});
		}

		[HttpPost]
		[Route("parking/exit")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult EndParking([FromBody] string vehicleReg)
		{
			if (string.IsNullOrWhiteSpace(vehicleReg))
			{
				return BadRequest("Vehicle registration number is required.");
			}

			var result = parkingService.EndParking(vehicleReg, DateTime.Now);
			if (result == null)
			{
				return NotFound($"No car found for registry number: {vehicleReg}.");
			}

			return Ok(result);
		}
	}
}
