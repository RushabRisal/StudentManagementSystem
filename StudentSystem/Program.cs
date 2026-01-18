
using StudentSystem.Contract;
using StudentSystem.IRepositories;

namespace StudentSystem;

class Program
{
    public static void Main()
    {
        StudentContract user = new();
        StudentRepository student = new();
        user.Id = 2;
        user.FirstName = "Anish";
        user.MiddleName = "Kumar";
        user.LastName = "Neupane";
        user.Age = 23;
        user.Sem = 7;
        user.Contact = "9808721460";
        student.CreateStudent(user);
    }
}