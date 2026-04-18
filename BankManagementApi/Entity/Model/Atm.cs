

namespace BankManagementApi.Model
{
    public class Atm
    {
        public int AtmId { get; set; }
        public string Location { get; set; }
    
        public decimal CashAvailable { get; set; }
    }
}
