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
        _builder = [];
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
    public List<StudentContract> GetStudent(string query)
    {
        using SqlConnection conn = new(ConnectionString);
        SqlCommand command = new(query,conn);
        try
        {
            conn.Open();
            SqlDataReader reader = command.ExecuteReader();
            List<StudentContract> students = [];
            while (reader.Read())
            {
                students.Add
                (new StudentContract{
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                    MiddleName = reader.GetString(reader.GetOrdinal("MiddleName")),
                    LastName = reader.GetString(reader.GetOrdinal("LastName")),
                    Age = reader.GetInt32(reader.GetOrdinal("Age")),
                    Sem = reader.GetInt32(reader.GetOrdinal("Sem")),
                    Contact = reader.GetString(reader.GetOrdinal("Contact"))
                });
            }
            reader.Close();
            return students;
        }catch(Exception error)
        {
            Console.WriteLine(error.Message);
        }
        return [];
    }
    public List<StudentContract> GetStudent(string query,int id)
    {
        using SqlConnection conn =new(ConnectionString);
        SqlCommand command = new(query,conn);
        command.Parameters.AddWithValue("@Id",id);
        try
        {
            List<StudentContract> students = [];
            conn.Open();
            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                students.Add(
                    new StudentContract
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                        MiddleName = reader.GetString(reader.GetOrdinal("MiddleName")),
                        LastName = reader.GetString(reader.GetOrdinal("LastName")),
                        Age = reader.GetInt32(reader.GetOrdinal("Age")),
                        Sem = reader.GetInt32(reader.GetOrdinal("Sem")),
                        Contact = reader.GetString(reader.GetOrdinal("Contact"))
                    }
                );   
            }
            reader.Close();
            return students;
        }catch(Exception error)
        {
            Console.WriteLine("error:"+error.Message);
        }
        return [];
    }
    public Boolean UpdateStudent(string query, StudentContract user)
    {
        using SqlConnection conn = new(ConnectionString);
        SqlCommand command = new(query,conn);
        command.Parameters.AddWithValue("@id",user.Id);
        command.Parameters.AddWithValue("@firstName",user.FirstName);
        command.Parameters.AddWithValue("@middleName",user.MiddleName);
        command.Parameters.AddWithValue("@lastName",user.LastName);
        command.Parameters.AddWithValue("@age",user.Age);
        command.Parameters.AddWithValue("@sem",user.Sem);
        command.Parameters.AddWithValue("@contact",user.Contact);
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
    public Boolean DeleteStudent(string query,int id)
    {
        using SqlConnection conn = new(ConnectionString);
        SqlCommand command = new(query,conn);
        command.Parameters.AddWithValue("@Id",id);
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