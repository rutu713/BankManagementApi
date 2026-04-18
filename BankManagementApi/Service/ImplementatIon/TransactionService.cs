using BankManagementApi.Model;
using BankManagementApi.Repositories.Defination;
using BankManagementApi.Service.Defination;
using BankManagementApi.Repositories.Implementation;

namespace BankManagementApi.Service.ImplementatIon
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepo _repository;

        public TransactionService(ITransactionRepo repository)
        {
            _repository = repository;
        }

        public List<Transaction> GetAll()
        {
            return _repository.GetAll();
        }

        public Transaction GetById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid Transaction Id");

            var transaction = _repository.GetById(id);

            if (transaction == null)
                throw new Exception("Transaction not found");

            return transaction;
        }

        public Transaction Add(Transaction transaction)
        {
            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));

            if (string.IsNullOrWhiteSpace(transaction.TransactionType))
                throw new Exception("Transaction Type is required");

            if (transaction.Amount <= 0)
                throw new Exception("Amount must be greater than zero");

            transaction.TransactionDate = DateTime.Now;

            _repository.Add(transaction);
            return transaction;
        }

        public Transaction Update(Transaction transaction)
        {
            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));

            if (transaction.TransactionId <= 0)
                throw new Exception("Invalid Transaction Id");

            var existing = _repository.GetById(transaction.TransactionId);

            if (existing == null)
                throw new Exception("Transaction not found");

            _repository.Update(transaction);
            return transaction;
        }

        public bool Delete(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid Transaction Id");

            var existing = _repository.GetById(id);

            if (existing == null)
                throw new Exception("Transaction not found");

            return _repository.Delete(id);
        }
    }
}
