using BankManagementApi.Service.Defination;
using BankManagementApi.Repositories.Defination;
using BankManagementApi.Model;
using BankManagementApi;
using BankManagementApi.Repositories.Implementation;


namespace BankManagementApi.Service.ImplementatIon
{
    public class AtmService: IAtmService
    {
        private readonly IAtmRepo _repository;
        public AtmService(IAtmRepo _repository)
        {
            _repository = _repository;
        }
        public List<Atm> GetAll()
        {
            return _repository.GetAll();
        }
        public Atm GetById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid ID");

            var Atm = _repository.GetById(id);
            if (Atm == null)

                throw new Exception("Atm not found");
            return Atm;
        }
        public Atm Add(Atm Atm)
        {
            if (Atm == null)
                throw new ArgumentNullException(nameof(Atm));

            if (string.IsNullOrWhiteSpace(Atm.Location))
                throw new Exception("Atm Location is required");

            return _repository.Add(Atm);
        }
        public bool Delete(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid ID");
            return _repository.Delete(id);
        }

        public Atm Update(Atm Atm)
        {
            if (Atm == null)
                throw new ArgumentNullException(nameof(Atm));

            if (Atm.AtmId <= 0)
                throw new ArgumentException("Invalid ID");

            var existingAtm = _repository.GetById(Atm.AtmId);

            if (existingAtm == null)
                throw new Exception("Atm not found");
            return _repository.Update(Atm);
        }

        bool IAtmService.Update(Atm atm)
        {
            throw new NotImplementedException();
        }
    }
}
