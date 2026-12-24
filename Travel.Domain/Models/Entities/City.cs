using System;
using System.Collections.Generic;
using System.Text;

namespace Travel.Domain.Models.Entities
{
	public class City
	{
		public int Id { get; set; }
		public string Name { get; set; }

		public int CountryId { get; set; }  // Foreign key to the Country entity
		public Country? Country { get; set; } = null; // Navigation property to the Country entity

		public ICollection<Airport>? Airports { get; set; } = null;
	}
}
