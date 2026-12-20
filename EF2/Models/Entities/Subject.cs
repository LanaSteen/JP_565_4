using System;
using System.Collections.Generic;
using System.Text;

namespace EF2.Models.Entities
{
	public class Subject
	{
		public int Id { get; set; }
		public string Name { get; set; }
		public List<Subject> Subjects { get; set; } // navigation property
	}
}
