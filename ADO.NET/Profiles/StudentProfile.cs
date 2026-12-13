using ADO.NET.Models.DTOs.StudentDTOs;
using ADO.NET.Models.Entities;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace ADO.NET.Profiles
{
	internal class StudentProfile : Profile
	{
		public StudentProfile()
		{
			CreateMap<Student, StudentDTO>().ReverseMap();
			CreateMap<Student, CreateStudentDTO>().ReverseMap();
			CreateMap<Student, UpdateStudentDTO>().ReverseMap();
		}
	}
}
