using System;
using System.Collections.Generic;
using System.Text;

namespace Travel.Domain.Models.Entities
{
	public class Gate
	{
		public int Id { get; set; }
		public string Code { get; set; }
		public int AirportId { get; set; }
		public Airport? Airport { get; set; } = null;
	}
}
