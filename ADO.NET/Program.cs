using ADO.NET.Menus;
using ADO.NET.Models.Entities;
using ADO.NET.Profiles;
using ADO.NET.Repositories.Implementations;
using ADO.NET.Services.Implementations;
using AutoMapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using MapperConfig = AutoMapper.MapperConfiguration;

namespace ADO.NET
{
	internal class Program
	{
		static void Main(string[] args)
		{

			///// ++ packages for appsettings.json
			///
			//Microsoft.Extensions.Configuration.Json  
			//Microsoft.Extensions.Configuration



			var config = new ConfigurationBuilder()
			.SetBasePath(Directory.GetCurrentDirectory())
			.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
			.Build();
			
			string connectionString = config.GetConnectionString("DefaultConnection");

			StudentsRepository studentsRepository = new StudentsRepository(connectionString);

			IMapper mapper = new MapperConfig(cfg =>
			{
				cfg.AddProfile<StudentProfile>();
			}, NullLoggerFactory.Instance).CreateMapper();

			StudentService studentService = new StudentService(studentsRepository, mapper);
			StudentMenu stMenu = new StudentMenu(studentService);

			stMenu.ShowMenu();
		}
	}
}
