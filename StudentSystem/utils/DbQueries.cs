/*
    StudentSystem.utils.DbQueries:
        Overview:
            -This class is responsible database configuration
            - Responsible for data exchange between the application and database
        Tools:
            - We have used SqlClient for connection and query passing.
*/
using Microsoft.Data.SqlClient;
using StudentSystem.Contract;
namespace StudentSystem.utils;

public class DbQueries
{
    private readonly string ConnectionString;
    private readonly SqlConnectionStringBuilder _builder;
    public DbQueries()
    {
        _builder = new();
        _builder["Data Source"] = "localhost";
        _builder["Database"] = "StudentManagement";
        _builder["Integrated Security"] = true;
        _builder["TrustServerCertificate"] = true;
        ConnectionString = _builder.ConnectionString;
    }
    public Boolean Insert(string query,StudentContract user)
    {
        using SqlConnection conn = new(ConnectionString);
        SqlCommand command = new(query,conn);
        command.Parameters.AddWithValue("@Id",user.Id);
        command.Parameters.AddWithValue("@FirstName", user.FirstName);
        command.Parameters.AddWithValue("@MiddleName", user.MiddleName);
        command.Parameters.AddWithValue("@LastName", user.LastName);
        command.Parameters.AddWithValue("@Age", user.Age);
        command.Parameters.AddWithValue("@Sem", user.Sem);
        command.Parameters.AddWithValue("@Contact", user.Contact);
        try
        {
            conn.Open();
            command.ExecuteNonQuery();
            return true;
        }catch(Exception error)
        {
            Console.WriteLine(error.Message);
        }
        return false;
    }
}