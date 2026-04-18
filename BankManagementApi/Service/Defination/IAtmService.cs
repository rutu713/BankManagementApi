using BankManagementApi.Model;
using BankManagementApi.Repositories.Defination;
using BankManagementApi.Service.Defination;


namespace BankManagementApi.Service.Defination
{
    public interface IAtmService
    {
        public List<Atm> GetAll();

        public Atm GetById(int id);

        public Atm Add(Atm atm);

        public bool Delete(int id);

        public bool Update(Atm atm);
    }
}
