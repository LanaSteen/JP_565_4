using System;
using System.Collections.Generic;
using System.Text;

namespace Travel.Domain.Models.Entities
{
	public class Airway
	{
		public int Id { get; set; }
		public string Name { get; set; }
		public ICollection<DepartureFlight>? DepartureFlights { get; set; } = null;
		public ICollection<ArrivalFlight>? ArrivalFlights { get; set; } = null;
	}
}
