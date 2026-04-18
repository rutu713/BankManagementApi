using BankManagementApi.Model;

namespace BankManagementApi.Repositories.Defination
{
    public interface ITransactionRepo
    {
        void Add(Transaction transaction);
        bool Delete(int id);
        List<Transaction> GetAll();
        Transaction GetById(int id);
        void Update(Transaction transaction);
    }
}
