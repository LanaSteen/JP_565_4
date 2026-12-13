using ADO.NET.Models.Entities;
using ADO.NET.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ADO.NET.Repositories.Implementations
{
	internal class TeacherRepository : ITeacherRepository
	{
		string connectionString = "Server=LAPTOP-HE9JLDVE; Database=School; Trusted_Connection=True; TrustServerCertificate=True;";




		public List<Teacher> GetAllTeachers()
		{
			List<Teacher> teachers = new List<Teacher>();
			using var connection = new SqlConnection(connectionString);

			using var command = new SqlCommand("select * from Teachers", connection);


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
				teachers.Add(MapTeacher(reader));

			}


			return teachers;

		}



		public Teacher GetTeacherById(int id)
		{


			var query = "select * from Teachers where id = @Id";


			using var connection = new SqlConnection(connectionString);
			using var command = new SqlCommand(query, connection);
			command.Parameters.AddWithValue("@Id", id);

			connection.Open();

			using var reader = command.ExecuteReader();

			if (reader.Read())
			{
				return MapTeacher(reader);
				//int id = Convert.ToInt32(reader["Id"]);
				//string firstName = reader["FirstName"].ToString();
				//string lastName = reader["LastName"].ToString();
				//int age = Convert.ToInt32(reader["Age"]);
				//string email = reader["Email"].ToString();
				//Console.WriteLine($"Found student: {firstName} {lastName}, Age: {age}, Email: {email}");
			}

			return null;
		}





		public int AddTeacher(Teacher teacher)
		{
			using var connection = new SqlConnection(connectionString);
			////cudi versia

			//using var command = new SqlCommand(
			//	$"insert into Students (FirstName, LastName, Age, Email) values ('{name}', '{lastName}', {age}, '{email}')", connection);

			var query = "insert into Teachers (FirstName, LastName) values (@FirstName, @LastName)";
			using var command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@FirstName", teacher.FirstName);
			command.Parameters.AddWithValue("@LastName", teacher.LastName);

			connection.Open();

			int rowsAffected = command.ExecuteNonQuery();
			return rowsAffected;
		}




		public int UpdateTeacher(Teacher teacher)
		{
			using var connection = new SqlConnection(connectionString);
			var query = "update Teachers set FirstName = @FirstName, LastName = @LastName where Id = @Id";
			using var command = new SqlCommand(query, connection);
			command.Parameters.AddWithValue("@Id", teacher.Id);
			command.Parameters.AddWithValue("@FirstName", teacher.FirstName);
			command.Parameters.AddWithValue("@LastName", teacher.LastName);
			connection.Open();
			int rowsAffected = command.ExecuteNonQuery();
			return rowsAffected;
		}



		public int DeleteTeacher(int id)
		{
			using var connection = new SqlConnection(connectionString);
			var query = "delete from Teachers where Id = @Id";
			using var command = new SqlCommand(query, connection);
			command.Parameters.AddWithValue("@Id", id);
			connection.Open();
			int rowsAffected = command.ExecuteNonQuery();
			return rowsAffected;
		}


		private Teacher MapTeacher(SqlDataReader reader)
		{
			Teacher st = new();
			st.Id = Convert.ToInt32(reader["Id"]);
			st.FirstName = reader["FirstName"].ToString();
			st.LastName = reader["LastName"].ToString();
			
			return st;
		}

	}
}
