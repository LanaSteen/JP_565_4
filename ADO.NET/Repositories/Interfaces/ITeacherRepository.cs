using ADO.NET.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ADO.NET.Repositories.Interfaces
{
	internal interface ITeacherRepository
	{
		List<Teacher> GetAllTeachers();
		Teacher GetTeacherById(int id);
		int AddTeacher(Teacher teacher);
		int UpdateTeacher(Teacher teacher);
		int DeleteTeacher(int id);
	}
}
