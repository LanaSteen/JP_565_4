using System;
using System.Collections.Generic;
using System.Text;

namespace ADO.NET.Models.Entities
{
	internal class Student
	{
		public int Id { get; set; }

		public string FirstName { get; set; }

		public string LastName { get; set; }

		public int Age { get; set; }

		public string Email { get; set; }

		public override string? ToString()
		{
			return $"{Id} {FirstName} {LastName} {Age} {Email}";
		}
	}
}
