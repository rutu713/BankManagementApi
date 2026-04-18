using BankManagementApi.Model;
using BankManagementApi.Repositories.Defination;

namespace BankManagementApi.Repositories.Implementation
{
    public class EmployeeRepo : IEmployeeRepo
    {
        private static List<Employee> employees = new List<Employee>();

        public List<Employee> GetAll()
        {
            return employees;
        }

        
        public Employee GetById(int id)
        {
            return employees.FirstOrDefault(x => x.EmployeeId == id);
        }

      
        public Employee Add(Employee employee)
        {
            employee.EmployeeId = employees.Count + 1;
            employees.Add(employee);
            return employee;
        }

  
        public Employee Update(Employee employee)
        {
            var existing = employees.FirstOrDefault(x => x.EmployeeId == employee.EmployeeId);

            if (existing != null)
            {
                existing.Name = employee.Name;
                existing.Position = employee.Position;
            }

            return existing;
        }

    
        public bool Delete(int id)
        {
            var employee = employees.FirstOrDefault(x => x.EmployeeId == id);

            if (employee != null)
            {
                employees.Remove(employee);
                return true;
            }

            return false;
        }
    }
}