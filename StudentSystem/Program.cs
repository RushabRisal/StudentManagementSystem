
using StudentSystem.Contract;
using StudentSystem.IRepositories;

namespace StudentSystem;

class Program
{
    public static void Main()
    {
        StudentContract user = new();
        StudentRepository student = new();
        // user.Id = 2;
        // user.FirstName = "Anish";
        // user.MiddleName = "Kumar";
        // user.LastName = "Neupane";
        // user.Age = 23;
        // user.Sem = 7;
        // user.Contact = "9808721460";
        // student.CreateStudent(user);
        var users = student.GetAll();
        Console.WriteLine("Id\tFirstName\tMiddleName\tLastName\tAge\tSem\tContact");
        foreach(var item in users)
        {
            Console.WriteLine($"{item.Id}\t{item.FirstName}\t\t{item.MiddleName}\t\t{item.LastName}\t\t{item.Age}\t{item.Sem}\t{item.Contact}");
        }
        Console.WriteLine("------------------");
        var StudentOfId = student.GetById(2);
        Console.WriteLine("Id\tFirstName\tMiddleName\tLastName\tAge\tSem\tContact");
        foreach(var item in StudentOfId)
        {
            Console.WriteLine($"{item.Id}\t{item.FirstName}\t\t{item.MiddleName}\t\t{item.LastName}\t\t{item.Age}\t{item.Sem}\t{item.Contact}");
        }
    }
}