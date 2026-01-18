/*
    StudentSystem.Contract.StudentContract:
        Overview:
            - This class is the user-defined datatype that is responsible of carrying data from user end to database and vise-versa
*/
namespace StudentSystem.Contract;

public class StudentContract
{    
    public int Id {get;set;}
    public string? FirstName{get;set;}
    public string? MiddleName{get;set;}
    public string? LastName{get;set;}
    public int Age{get;set;}
    public int Sem{get;set;}
    public string? Contact{get;set;}
}