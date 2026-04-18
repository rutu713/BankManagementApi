using BankManagementApi.Model;

namespace BankManagementApi.Repositories.Defination
{
    public interface ICustomerRepo
    {
     List<Customer> GetAll();
     Customer GetById(int id);

     Customer Add(Customer customer);

     bool Delete(int id);

     Customer Update(Customer customer);

    }
}
