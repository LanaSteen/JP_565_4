using ADO.NET.Models;
using ADO.NET.Repositories;
using Microsoft.Data.SqlClient;

namespace ADO.NET
{
	internal class Program
	{
		static void Main(string[] args)
		{


			StudentsRepository studentsRepository = new StudentsRepository();


			//// read
			var students = studentsRepository.GetAllStudents();
			foreach (var item in students)
			{
				Console.WriteLine(item);
			}


			Console.WriteLine("Enter id to find student:");
			int findId = int.Parse(Console.ReadLine());

			var student = studentsRepository.GetStudentById(findId);

			Console.WriteLine(student);



			////// read by id



			// add
			Student newStudent = new();

			newStudent.FirstName= Console.ReadLine();
			newStudent.LastName = Console.ReadLine();
			newStudent.Age = int.Parse(Console.ReadLine());
			newStudent.Email = Console.ReadLine();

			int rowefectednumber =studentsRepository.AddStudent(newStudent);

			Console.WriteLine($"Rows affected: {rowefectednumber}");

			//dry

		}

	}
}
