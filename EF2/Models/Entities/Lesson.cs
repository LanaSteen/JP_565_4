using System;
using System.Collections.Generic;
using System.Text;

namespace EF2.Models.Entities
{
	public class Lesson
	{
		public int Id { get; set; }
		public int TeacherId { get; set; } // fk
		public Teacher Teacher { get; set; } // navigation property
		public int SubjectId { get; set; }  // fk
		public Subject Subject { get; set; } // navigation property
		public List<Schedule> Schedules { get; set; } // navigation property
	}
}
