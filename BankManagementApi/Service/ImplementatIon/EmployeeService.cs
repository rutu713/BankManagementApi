 using BankManagementApi.Model;
using BankManagementApi.Repositories.Defination;
using BankManagementApi.Service.Defination;

namespace BankManagementApi.Service.ImplementatIon
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepo _repository;

        public EmployeeService(IEmployeeRepo repository)
        {
            _repository = repository;
        }

        public List<Employee> GetAll()
        {
            return _repository.GetAll();
        }

        public Employee GetById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid Employee Id");
            var employee = _repository.GetById(id);
            if (employee == null)
                throw new Exception("Employee not found");
            return employee;
        }

        public Employee Add(Employee employee)
        {
            if (employee == null)
                throw new ArgumentNullException(nameof(employee));
            if (string.IsNullOrWhiteSpace(employee.Name))

                throw new Exception("Employee Name is required");
            if (string.IsNullOrWhiteSpace(employee.Position))

                throw new Exception("Employee Position is required");
            return _repository.Add(employee);
        }
        public bool Delete(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid Employee Id");
            return _repository.Delete(id);
        }
        public Employee Update(Employee employee)
        {
            if (employee == null)
                throw new ArgumentNullException(nameof(employee));

            if (employee.EmployeeId <= 0)
                throw new ArgumentException("Invalid Employee Id");

            var existingEmployee = _repository.GetById(employee.EmployeeId);
            if (existingEmployee == null)
                throw new Exception("Employee not found");
            return _repository.Update(employee);
        }
    }

}

