using Dapper;
using Microsoft.Data.SqlClient;
using Model;

namespace DataAccessLayer
{
    public class DapperRepository : IRepository
    {
        private readonly string _connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=E:\DecanatPRO\DataAccessLayer\DecanatDB.mdf;Integrated Security=True"; public void Create(Student student)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Execute("INSERT INTO Students (Name, Speciality, [Group]) VALUES (@Name, @Speciality, @Group)", student);
        }

        public List<Student> ReadAll()
        {
            using var connection = new SqlConnection(_connectionString);
            return connection.Query<Student>("SELECT * FROM Students").ToList();
        }

        public Student ReadById(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            return connection.QueryFirstOrDefault<Student>("SELECT * FROM Students WHERE Id = @Id", new { Id = id });
        }

        public void Delete(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Execute("DELETE FROM Students WHERE Id = @Id", new { Id = id });
        }
    }
}