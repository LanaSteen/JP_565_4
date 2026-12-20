using EF.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EF.Data
{
	public class SchoolDbContext : DbContext
	{
		public SchoolDbContext(
			DbContextOptions<SchoolDbContext> options)
			: base(options)
		{
		}

		public DbSet<Teacher> Teachers { get; set; }
		public DbSet<Lesson> Lessons { get; set; }
		public DbSet<Subject> Subjects { get; set; }
		public DbSet<Schedule> Schedules { get; set; }
		public DbSet<Student> Students { get; set; }
	}
}