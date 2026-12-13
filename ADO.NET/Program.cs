using ADO.NET.Menus;
using ADO.NET.Models.Entities;
using ADO.NET.Profiles;
using ADO.NET.Repositories.Implementations;
using ADO.NET.Services.Implementations;
using AutoMapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging.Abstractions;
using MapperConfig = AutoMapper.MapperConfiguration;

namespace ADO.NET
{
	internal class Program
	{
		static void Main(string[] args)
		{
			StudentsRepository studentsRepository = new StudentsRepository();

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
