using System;
using System.Collections.Generic;
using System.Text;

namespace Travel.Domain.Models.Entities
{
	public class Airport
	{
		public int Id { get; set; }
		public string Code { get; set; }
		public string Name { get; set; }
		public int CityId { get; set; }
		public City? City { get; set; } = null;	

		public ICollection<Flight>? DepartureFlights { get; set; } = null;
		public ICollection<Flight>? ArrivalFlights { get; set; } = null;
		public ICollection<Gate>? Gates { get; set; } = null;

	}
}
