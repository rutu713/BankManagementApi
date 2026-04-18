using BankManagementApi.Model;
using BankManagementApi.Repositories.Defination;

namespace BankManagementApi.Repositories.Implementation
{
    public class AtmRepo : IAtmRepo
    {
        private static List<Atm> atms = new List<Atm>();

        public List<Atm> GetAll()
        {
            return atms;
        }

        
        public Atm GetById(int id)
        {
            return atms.FirstOrDefault(x => x.AtmId == id);
        }

      
        public Atm Add(Atm atm)
        {
            atm.AtmId = atms.Count + 1; 
            atms.Add(atm);
            return atm;
        }

       
        public Atm Update(Atm atm)
        {
            var existing = atms.FirstOrDefault(x => x.AtmId == atm.AtmId);

            if (existing != null)
            {
                existing.Location = atm.Location;
                existing.CashAvailable = atm.CashAvailable;
            }

            return existing;
        }

        
        public bool Delete(int id)
        {
            var atm = atms.FirstOrDefault(x => x.AtmId == id);

            if (atm != null)
            {
                atms.Remove(atm);
                return true;
            }

            return false;
        }
    }
}