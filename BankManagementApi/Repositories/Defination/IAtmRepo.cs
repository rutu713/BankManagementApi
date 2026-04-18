using BankManagementApi.Model;

namespace BankManagementApi.Repositories.Defination
{
    public interface IAtmRepo
    {
       List<Atm> GetAll();
        Atm GetById(int id);

        Atm Add(Atm atm);

        bool Delete (int id);

        Atm Update (Atm atm);

    }
}
