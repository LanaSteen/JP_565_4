using EF.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace EF
{
	internal class Program
	{
		static void Main(string[] args)
		{
			var config = new ConfigurationBuilder()
			.SetBasePath(Directory.GetCurrentDirectory())
			.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
			.Build();

			var configuration = new ConfigurationBuilder()
	.AddJsonFile("appsettings.json", optional: false)
	.Build();

			var connectionString = configuration
				.GetConnectionString("DefaultConnection");

			var options = new DbContextOptionsBuilder<SchoolDbContext>()
				.UseSqlServer(connectionString)
				.Options;

			using var context = new SchoolDbContext(options);
		}
	}
}


//Code first - ef

//Microsoft.EntityFrameworkCore.SqlServer
//Microsoft.EntityFrameworkCore.Design
//Microsoft.EntityFrameworkCore.Tools