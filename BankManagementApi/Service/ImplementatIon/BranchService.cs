using BankManagementApi.Model;
using BankManagementApi.Repositories.Defination;
using BankManagementApi.Service.Defination;

public class BranchService : IBranchService
{
    private readonly IBranchRepo _repository;

    public BranchService(IBranchRepo repository)
    {
        _repository = repository;
    }

    public List<Branch> GetAll()
    {
        return _repository.GetAll();
    }

    public Branch GetById(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid ID");

        var branch = _repository.GetById(id);

        if (branch == null)
            throw new Exception("Branch not found");

        return branch;
    }

    public Branch Add(Branch branch)
    {
        if (branch == null)
            throw new ArgumentNullException(nameof(branch));

        if (string.IsNullOrWhiteSpace(branch.BranchName))
            throw new Exception("Branch Name is required");

        if (string.IsNullOrWhiteSpace(branch.Location))
            throw new Exception("Branch Location is required");

        return _repository.Add(branch);
    }

    public Branch Update(Branch branch)
    {
        if (branch.BranchId <= 0)
            throw new Exception("Invalid ID");

        var existing = _repository.GetById(branch.BranchId);

        if (existing == null)
            throw new Exception("Branch not found");

        return _repository.Update(branch);
    }

    public bool Delete(int id)
    {
        var branch = _repository.GetById(id);

        if (branch == null)
            throw new Exception("Branch not found");

        return _repository.Delete(id);
    }
}