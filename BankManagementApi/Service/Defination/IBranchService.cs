using BankManagementApi.Model;

namespace BankManagementApi.Service.Defination
{
    public interface IBranchService
    {
        public List<Branch> GetAll();

        public Branch GetById(int id);

        public Branch Add(Branch branch);

        public bool Delete(int id);

        public Branch Update(Branch branch);

    }
}
