using BankManagementApi.Model;

namespace BankManagementApi.Service.Defination
{
    public interface ITransactionService
    {
    
            List<Transaction> GetAll();

            Transaction GetById(int id);

            Transaction Add(Transaction transaction);

            Transaction Update(Transaction transaction);

            bool Delete(int id);
        }
    }

