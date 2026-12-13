using ADO.NET.Models.DTOs.StudentDTOs;
using ADO.NET.Models.Entities;
using ADO.NET.Repositories.Interfaces;
using ADO.NET.Services.Intefaces;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace ADO.NET.Services.Implementations
{
	internal class StudentService : IStudentService
	{

		private readonly IMapper _mapper;
		private readonly IStudentsRepository _studentsRepository;
		public StudentService(
			IStudentsRepository studentsRepository, 
			IMapper mapper)
		{
			_studentsRepository = studentsRepository;
			_mapper = mapper;
		}

		public List<StudentDTO> GetAllStudents()
		{
			 var students = _studentsRepository.GetAllStudents();

			return _mapper.Map<List<StudentDTO>>(students);

			//return students.Select(s => new StudentDTO
			//{
			//	Id = s.Id,
			//	FirstName = s.FirstName,
			//	LastName = s.LastName,
			//	Age = s.Age,
			//	Email = s.Email
			//}).ToList();
		}

		public StudentDTO GetStudentById(int id)
		{
			var student = _studentsRepository.GetStudentById(id);
			if (student == null)
			{
				throw new ArgumentException("Student not found");
			}

			return _mapper.Map<StudentDTO>(student);

			//return new StudentDTO
			//{
			//	Id = student.Id,
			//	FirstName = student.FirstName,
			//	LastName = student.LastName,
			//	Age = student.Age,
			//	Email = student.Email
			//};
		}

		public int AddStudent(CreateStudentDTO createStudentDTO)
		{
			var student = _mapper.Map<Student>(createStudentDTO);
			//var student = new Student
			//{
			//	FirstName = createStudentDTO.FirstName,
			//	LastName = createStudentDTO.LastName,
			//	Age = createStudentDTO.Age,
			//	Email = createStudentDTO.Email
			//};
			return _studentsRepository.AddStudent(student);
		}


		public int UpdateStudent(UpdateStudentDTO studentDTO, int id)
		{
			var existingStudent = _studentsRepository.GetStudentById(id);  // 1

			//var student = _mapper.Map<Student>(studentDTO); 
			
			
			// 2
			 var student = _mapper.Map(studentDTO, existingStudent);

			//var student = new Student
			//{
			//	Id = studentDTO.Id,
			//	FirstName = studentDTO.FirstName,
			//	LastName = studentDTO.LastName,
			//	Age = studentDTO.Age,
			//	Email = studentDTO.Email
			//};
			return _studentsRepository.UpdateStudent(student);
		}


		public int DeleteStudent(int id)
		{
			var student = _studentsRepository.GetStudentById(id); 
			if (student == null)
			{
				throw new ArgumentException("Student not found");
			}
			return _studentsRepository.DeleteStudent(id);
		}

		//getAll
		//	getById
		//	Add

	}
}
