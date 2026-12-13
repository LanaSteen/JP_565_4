using ADO.NET.Models.DTOs.StudentDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ADO.NET.Services.Intefaces
{
	internal interface IStudentService
	{
		List<StudentDTO> GetAllStudents();
		StudentDTO GetStudentById(int id);
		int AddStudent(CreateStudentDTO createStudentDTO);
		int UpdateStudent(UpdateStudentDTO studentDTO, int id);
		int DeleteStudent(int id);
	}
}
