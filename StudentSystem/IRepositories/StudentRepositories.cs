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
    public List<StudentContract> GetAll()
    {
        string query = @"SELECT * FROM dbo.StudentSystem";
        List<StudentContract> students;
        students = _dbQueries.GetStudent(query);
        if(students == null) return [];
        return students;
    }
    public List<StudentContract> GetById(int id)
    {
        string query = @"SELECT * FROM dbo.StudentSystem WHERE Id = @Id";
        List<StudentContract> students;
        students = _dbQueries.GetStudent(query,id);
        if(students == null) return [];
        return students;
    }
    public bool UpdateUser(int id,StudentContract user)
    {
        string query = @"UPDATE dbo.StudentSystem
                         SET Id = @id, FirstName = @firstName, MiddleName = @middleName, LastName = @lastName, Age = @age, Sem = @sem, Contact = @contact
                         WHERE Id = @id";
        var resp = _dbQueries.UpdateStudent(query,user);
        if(!resp) return false;
        return true;
    }
    public bool DeleteStudentById(int id)
    {
        string query = @"DELETE FROM dbo.StudentSystem WHERE Id = @Id";
        bool resp = _dbQueries.DeleteStudent(query,id);
        if(resp) return true;
        return false;
    }
}