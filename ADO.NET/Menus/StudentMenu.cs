using ADO.NET.Models.DTOs.StudentDTOs;
using ADO.NET.Services.Intefaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ADO.NET.Menus
{
	internal class StudentMenu
	{
		private readonly IStudentService _studentService;

		public StudentMenu(IStudentService studentService)
		{
			_studentService = studentService;
		}

		public void ShowMenu()
		{
			while (true)
			{
				Console.WriteLine("Student Menu:");
				Console.WriteLine("1. Get all students");
				Console.WriteLine("2. Get student by ID");
				Console.WriteLine("3. Add a new student");
				Console.WriteLine("4. Update a student");
				Console.WriteLine("5. Delete a student");
				Console.WriteLine("6. Exit");
				var choice = Console.ReadLine();
				switch (choice)
				{
					case "1":
						GetAllStudents();
						break;
					case "2":
						GetStudentById();
						break;
					case "3":
						AddStudent();
						break;
					case "4":
						UpdateStudent();
						break;
					case "5":
						DeleteStudent();
						break;
					case "6":
						return;
					default:
						Console.WriteLine("Invalid choice, please try again.");
						break;
				}
			}
		}


		private void GetAllStudents()
		{
			var students = _studentService.GetAllStudents();
			foreach (var student in students)
			{
				Console.WriteLine(student);
			}
		}

		private void GetStudentById()
		{
			Console.WriteLine("Enter student ID:");
			if (int.TryParse(Console.ReadLine(), out int id))
			{
				try
				{
					var student = _studentService.GetStudentById(id);
					Console.WriteLine(student);
				}
				catch (ArgumentException ex)
				{
					Console.WriteLine(ex.Message);
				}
			}
			else
			{
				Console.WriteLine("Invalid ID format.");
			}
		}


		private void AddStudent()
		{
			Console.WriteLine("Enter first name:");
			var firstName = Console.ReadLine();
			Console.WriteLine("Enter last name:");
			var lastName = Console.ReadLine();
			Console.WriteLine("Enter age:");
			if (!int.TryParse(Console.ReadLine(), out int age))
			{
				Console.WriteLine("Invalid age format.");
				return;
			}
			Console.WriteLine("Enter email:");
			var email = Console.ReadLine();
			var createStudentDTO = new CreateStudentDTO
			{
				FirstName = firstName,
				LastName = lastName,
				Age = age,
				Email = email
			};
			int rowsAffected = _studentService.AddStudent(createStudentDTO);
			if (rowsAffected > 0)
			{
				Console.WriteLine("Student added successfully.");

			}
			else
			{
				Console.WriteLine("Failed to add student.");
			}
		}


		private void UpdateStudent()
		{
			Console.WriteLine("Enter student ID to update:");
			if (!int.TryParse(Console.ReadLine(), out int id))
			{
				Console.WriteLine("Invalid ID format.");
				return;
			}
			Console.WriteLine("Enter new first name:");
			var firstName = Console.ReadLine();
			Console.WriteLine("Enter new last name:");
			var lastName = Console.ReadLine();
			Console.WriteLine("Enter new age:");
			if (!int.TryParse(Console.ReadLine(), out int age))
			{
				Console.WriteLine("Invalid age format.");
				return;
			}
			Console.WriteLine("Enter new email:");
			var email = Console.ReadLine();
			var studentDTO = new UpdateStudentDTO
			{
			
				FirstName = firstName,
				LastName = lastName,
				Age = age,
				Email = email
			};
			int rowsAffected = _studentService.UpdateStudent(studentDTO, id);
			if (rowsAffected > 0)
			{
				Console.WriteLine("Student updated successfully.");
			}
			else
			{
				Console.WriteLine("Failed to update student.");
			}
		}

		private void DeleteStudent()
		{
			Console.WriteLine("Enter student ID to delete:");
			if (!int.TryParse(Console.ReadLine(), out int id))
			{
				Console.WriteLine("Invalid ID format.");
				return;
			}
			try
			{
				int rowsAffected = _studentService.DeleteStudent(id);
				if (rowsAffected > 0)
				{
					Console.WriteLine("Student deleted successfully.");
				}
				else
				{
					Console.WriteLine("Failed to delete student.");
				}
			}
			catch (ArgumentException ex)
			{
				Console.WriteLine(ex.Message);
			}
		}
	}
}
