using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EF2.Models.Entities
{
	public class Teacher
	{

		public int Id { get; set; }
		[Required]
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public List<Lesson> Lessons { get; set; } // navigation property
	}
}
