using BankManagementApi.Model;
using BankManagementApi.Repositories.Defination;
using BankManagementApi.Service.Defination;

namespace BankManagementApi.Service.Defination
{
    public interface ICustomerService
    {
        public List<Customer> GetAll();

        public Customer GetById(int id);

        public Customer Add(Customer customer);

        public Customer Update(Customer customer);

        public bool Delete(int id);
    }
}
