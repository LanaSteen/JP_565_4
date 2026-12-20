using System;
using System.Collections.Generic;
using System.Text;

namespace EF2.Models.Entities
{
	public class Student
	{
		public int Id { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public int Age { get; set; }
		public string Email { get; set; }
		public List<Schedule> Schedule { get; set; }
	}
}
