using System;
using System.Collections.Generic;
using System.Text;

namespace ADO.NET.Models.DTOs.StudentDTOs
{
	internal class CreateStudentDTO
	{
		public string FirstName { get; set; }

		public string LastName { get; set; }

		public int Age { get; set; }

		public string Email { get; set; }
	}
}
