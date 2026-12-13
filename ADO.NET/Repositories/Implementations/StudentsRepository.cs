using ADO.NET.Models.Entities;
using ADO.NET.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ADO.NET.Repositories.Implementations
{
	internal class StudentsRepository : IStudentsRepository
	{
		string connectionString = "Server=LAPTOP-HE9JLDVE; Database=School; Trusted_Connection=True; TrustServerCertificate=True;";



		public List<Student> GetAllStudents()
		{
			List<Student> students = new List<Student>();
			using var connection = new SqlConnection(connectionString);

			using var command = new SqlCommand("select * from Students", connection);


			connection.Open();

			using var reader = command.ExecuteReader();

			while (reader.Read())
			{
				//int Id = reader.GetInt32(0);
				//int id = int.Parse(reader["Id"].ToString());
				//int id = Convert.ToInt32(reader["Id"]);
				//string firstName = reader["FirstName"].ToString();
				//string lastName = reader["LastName"].ToString();
				//int age = Convert.ToInt32(reader["Age"]);
				//string email = reader["Email"].ToString();
				students.Add(MapStudent(reader));

			}


			return students;

		}


		public Student GetStudentById(int id)
		{

			
			var query = "select * from Students where id = @Id";


			using var connection = new SqlConnection(connectionString);
			using var command = new SqlCommand(query, connection);
			command.Parameters.AddWithValue("@Id", id);

			connection.Open();

			using var reader = command.ExecuteReader();

			if (reader.Read())
			{
				return MapStudent(reader);
				//int id = Convert.ToInt32(reader["Id"]);
				//string firstName = reader["FirstName"].ToString();
				//string lastName = reader["LastName"].ToString();
				//int age = Convert.ToInt32(reader["Age"]);
				//string email = reader["Email"].ToString();
				//Console.WriteLine($"Found student: {firstName} {lastName}, Age: {age}, Email: {email}");
			}

			return null;
		}



		public int AddStudent(Student student)
		{
			using var connection = new SqlConnection(connectionString);
			////cudi versia

			//using var command = new SqlCommand(
			//	$"insert into Students (FirstName, LastName, Age, Email) values ('{name}', '{lastName}', {age}, '{email}')", connection);

			var query = "insert into Students (FirstName, LastName, Age, Email) values (@FirstName, @LastName, @Age, @Email)";
			using var command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@FirstName", student.FirstName);
			command.Parameters.AddWithValue("@LastName", student.LastName);
			command.Parameters.AddWithValue("@Age", student.Age);
			command.Parameters.AddWithValue("@Email", student.Email);

			connection.Open();

			int rowsAffected = command.ExecuteNonQuery();
			return rowsAffected;
		}


		public int UpdateStudent(Student student)
		{
			using var connection = new SqlConnection(connectionString);
			var query = "update Students set FirstName = @FirstName, LastName = @LastName, Age = @Age, Email = @Email where Id = @Id";
			using var command = new SqlCommand(query, connection);
			command.Parameters.AddWithValue("@Id", student.Id);
			command.Parameters.AddWithValue("@FirstName", student.FirstName);
			command.Parameters.AddWithValue("@LastName", student.LastName);
			command.Parameters.AddWithValue("@Age", student.Age);
			command.Parameters.AddWithValue("@Email", student.Email);
			connection.Open();
			int rowsAffected = command.ExecuteNonQuery();
			return rowsAffected;
		}


		public int DeleteStudent(int id)
		{
			using var connection = new SqlConnection(connectionString);
			var query = "delete from Students where Id = @Id";
			using var command = new SqlCommand(query, connection);
			command.Parameters.AddWithValue("@Id", id);
			connection.Open();
			int rowsAffected = command.ExecuteNonQuery();
			return rowsAffected;
		}


		private Student MapStudent(SqlDataReader reader)
		{
			Student st = new();
			st.Id = Convert.ToInt32(reader["Id"]);
			st.FirstName = reader["FirstName"].ToString();
			st.LastName = reader["LastName"].ToString();
			st.Age = Convert.ToInt32(reader["Age"]);
			st.Email = reader["Email"].ToString();
			return st	;
		}
	}
}
