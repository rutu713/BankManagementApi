using BankManagementApi.Model;

namespace BankManagementApi.Repositories.Defination
{
    public interface IBranchRepo
    {
        List<Branch> GetAll();
        Branch GetById(int id);

        Branch Add (Branch branch);

        bool Delete(int id);

        Branch Update(Branch branch);

    }
}
