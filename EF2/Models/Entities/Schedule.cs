using System;
using System.Collections.Generic;
using System.Text;

namespace EF2.Models.Entities
{
	public class Schedule
	{
		public int Id { get; set; }
		public int StudentId { get; set; }  //fk
		public Student Student { get; set; }  // navigation property
		public int LessonId { get; set; }  //fk
		public Lesson Lesson { get; set; } // navigation property
	}
}
