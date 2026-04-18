using BankManagementApi.Model;

namespace BankManagementApi.Repositories.Defination
{
    public interface IAccountRepo
    {
  
            List<Account> GetAll();
            Account GetById(int id);
            Account Add(Account account);
            bool Delete(int id);
            Account Update(Account account);

    }
}



