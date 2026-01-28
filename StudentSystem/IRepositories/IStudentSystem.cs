/*
    StudentSystem.IRepositories.IStudent:
        Overview:
            - This is the interface that contents common methods without any definition
            - This must be implemented by other classes.
*/
namespace StudentSystem.IRepositories;
using StudentSystem.Contract;
public interface IStudent<T>
{
    void  CreateStudent(T user);
    List<T> GetAll();
    List<T> GetById(int id);
    bool DeleteStudentById(int id);
    bool UpdateUser(int id, StudentContract user);
}