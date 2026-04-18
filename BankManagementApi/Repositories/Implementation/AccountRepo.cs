using BankManagementApi.Model;
using BankManagementApi.Repositories.Defination;

namespace BankManagementApi.Repositories.Implementation
{
    public class AccountRepo : IAccountRepo
    {
        private static List<Account> accounts = new List<Account>();

     
        public List<Account> GetAll()
        {
            return accounts;
        }

    
        public Account GetById(int id)
        {
            return accounts.FirstOrDefault(x => x.AccountId == id);
        }

       
        public Account Add(Account account)
        {
            account.AccountId = accounts.Count + 1; 
            accounts.Add(account);
            return account;
        }

      
        public Account Update(Account account)
        {
            var existing = accounts.FirstOrDefault(x => x.AccountId == account.AccountId);

            if (existing != null)
            {
                existing.AccountType = account.AccountType;
                existing.AccountNumber = account.AccountNumber;
                existing.Balance = account.Balance;
            }

            return existing;
        }

   
        public bool Delete(int id)
        {
            var account = accounts.FirstOrDefault(x => x.AccountId == id);

            if (account != null)
            {
                accounts.Remove(account);
                return true;
            }

            return false;
        }
    }
}