using BankManagementApi.Model;
using BankManagementApi.Repositories.Defination;

namespace BankManagementApi.Repositories.Implementation
{
    public class TransactionRepo : ITransactionRepo
    {
        private static List<Transaction> transactions = new List<Transaction>();

     
        public void Add(Transaction transaction)
        {
            transaction.TransactionId = transactions.Count + 1; 
            transactions.Add(transaction);
        }

       
        public List<Transaction> GetAll()
        {
            return transactions;
        }

       
        public Transaction GetById(int id)
        {
            return transactions.FirstOrDefault(x => x.TransactionId == id);
        }

       
        public void Update(Transaction transaction)
        {
            var existing = transactions.FirstOrDefault(x => x.TransactionId == transaction.TransactionId);

            if (existing != null)
            {
                existing.AccountId = transaction.AccountId;
                existing.Amount = transaction.Amount;
                existing.TransactionType = transaction.TransactionType;
                existing.TransactionDate = transaction.TransactionDate;
            }
        }

      
        public bool Delete(int id)
        {
            var transaction = transactions.FirstOrDefault(x => x.TransactionId == id);

            if (transaction != null)
            {
                transactions.Remove(transaction);
                return true;
            }

            return false;
        }
    }
}