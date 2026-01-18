/*
    StudentSystem.IRepositories.IStudent:
        Overview:
            - This is the interface that contents common methods without any definition
            - This must be implemented by other classes.
*/
namespace StudentSystem.IRepositories;

public interface IStudent<T>
{
    void  CreateStudent(T user);
    // T GetAll();     
}