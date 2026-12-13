using System;
using System.Collections.Generic;
using System.Text;

namespace ADO.NET.Models.DTOs.StudentDTOs
{
	internal class StudentDTO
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
