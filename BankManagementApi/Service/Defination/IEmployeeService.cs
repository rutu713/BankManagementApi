using BankManagementApi.Model;

namespace BankManagementApi.Service.Defination
{
    public interface IEmployeeService
    {
        List<Employee> GetAll();

        Employee GetById(int id);

        Employee Add(Employee employee);

        Employee Update(Employee employee);

        bool Delete(int id);
    }
}
