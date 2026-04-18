using BankManagementApi.Model;
using BankManagementApi.Repositories.Defination;

namespace BankManagementApi.Repositories.Implementation
{
    public class BranchRepo : IBranchRepo
    {
        private static List<Branch> branches = new List<Branch>();

    
        public List<Branch> GetAll()
        {
            return branches;
        }

       
        public Branch GetById(int id)
        {
            return branches.FirstOrDefault(x => x.BranchId == id);
        }

        
        public Branch Add(Branch branch)
        {
            branch.BranchId = branches.Count + 1; 
            branches.Add(branch);
            return branch;
        }

  
        public Branch Update(Branch branch)
        {
            var existing = branches.FirstOrDefault(x => x.BranchId == branch.BranchId);

            if (existing != null)
            {
                existing.BranchName = branch.BranchName;
                existing.Location = branch.Location;
            }

            return existing;
        }

        public bool Delete(int id)
        {
            var branch = branches.FirstOrDefault(x => x.BranchId == id);

            if (branch != null)
            {
                branches.Remove(branch);
                return true;
            }

            return false;
        }
    }
}