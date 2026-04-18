
using BankManagementApi.Model;

namespace BankManagementApi.Service.Defination
{
    public interface IAccountService
    {
        List<Account> GetAll();
        Account GetById(int id);
        Account Add(Account account);
        Account Update(Account account);
        bool Delete(int id);


    
    }
}
