using BankManagementApi.Model;

namespace BankManagementApi.Repositories.Defination
{
    public interface IEmployeeRepo
    {
        List<Employee> GetAll();
        Employee GetById(int id);

        Employee Add(Employee employee);

        bool Delete(int id);

        Employee Update(Employee employee);

    }
}
