using ADO.NET.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ADO.NET.Repositories.Interfaces
{
	internal interface IStudentsRepository
	{
		List<Student> GetAllStudents();
		Student GetStudentById(int id);
		int AddStudent(Student student);
		int UpdateStudent(Student student);
		int DeleteStudent(int id);


	}
}
