/*
    StudentSystem.IRepositories.StudentRepository:
        Overview:
            - This namespace implements the StudentSystem.IRepositories.IStudentSystem interface
            - implemented CreateStudent Method that is reponsible for inserting students to the record/database 
*/
using StudentSystem.Contract;
using StudentSystem.utils;
namespace StudentSystem.IRepositories;
public class StudentRepository: IStudent<StudentContract>
{
    private readonly DbQueries _dbQueries;
    public StudentRepository()
    {
        _dbQueries = new();
    }
    public void CreateStudent(StudentContract user)
    {
       
        string query = @"
        INSERT INTO dbo.StudentSystem 
        (Id,FirstName, MiddleName, LastName, Age, Sem, Contact) 
        VALUES 
        (@Id,@FirstName, @MiddleName, @LastName, @Age, @Sem, @Contact)";
            
        bool resp = _dbQueries.Insert(query,user);
        if (resp) 
            Console.WriteLine("Student Added Successfully");
        else
            Console.WriteLine("Failed to add Student");

    }
}