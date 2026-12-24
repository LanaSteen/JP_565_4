using System;
using System.Collections.Generic;
using System.Text;

namespace Travel.Domain.Models.Entities
{
	public class Flight
	{
		public int Id { get; set; }
		public string FlightNumber { get; set; }
		public DateTime DepartureTime { get; set; }
		public DateTime ArrivalTime { get; set; }

		public int AirwayId { get; set; }
		public Airway Airway { get; set; }

		public int DepartureAirportId { get; set; }  //1
		public Airport? DepartureAirport { get; set; } = null;

		public int ArrivalAirportId { get; set; }
		public Airport? ArrivalAirport { get; set; } = null;

	}
}
