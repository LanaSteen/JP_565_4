using System;
using System.Collections.Generic;
using System.Text;
using Travel.Domain.Models.Entities;

namespace Travel.Domain.Models.DTOs.CountyDTOs
{
	public class CountryDTO
	{
		public int Id { get; set; }
		public string Name { get; set; }
		public ICollection<City>? Cities { get; set; } = null;
	}
}
