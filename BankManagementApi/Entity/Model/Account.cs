

namespace BankManagementApi.Model
{
    public class Account
    {
        public int AccountId { get; set; }
        public string AccountType { get; set; }

        public string AccountNumber { get; set; }

        public decimal Balance { get; set; }

    }
}
