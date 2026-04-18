using BankManagementApi.Model;
using BankManagementApi.Repositories.Defination;
using BankManagementApi.Service.Defination;

namespace BankManagementApi.Service.ImplementatIon
{
    public class CustomerService : ICustomerService
    {


          private readonly ICustomerRepo _repository;
            public CustomerService(ICustomerRepo repository)
            {
                _repository = repository;
            }
            public List<Customer> GetAll()
            {
                return _repository.GetAll();
            }
            public Customer GetById(int id)
            {
                if (id <= 0)
                    throw new ArgumentException("Invalid Customer Id");

                var customer = _repository.GetById(id);

                if (customer == null)
                    throw new Exception("Customer not found");

                return customer;
            }
            public Customer Add(Customer customer)
            {
                if (customer == null)
                    throw new ArgumentNullException(nameof(customer));

                if (string.IsNullOrWhiteSpace(customer.Name))
                    throw new Exception("Name is required");

                if (string.IsNullOrWhiteSpace(customer.Email))
                    throw new Exception("Email is required");

                var all = _repository.GetAll();

                if (all.Any(x => x.Email.ToLower() == customer.Email.ToLower()))
                    throw new Exception("Customer with this email already exists");

                return _repository.Add(customer);
            }
            public Customer Update(Customer customer)
            {
                if (customer.CustomerId <= 0)
                    throw new Exception("Invalid Customer Id");

                var existing = _repository.GetById(customer.CustomerId);

                if (existing == null)
                    throw new Exception("Customer not found");

                existing.Name = customer.Name;
                existing.Email = customer.Email;

                return _repository.Update(existing);
            }
            public bool Delete(int id)
            {
                if (id <= 0)
                    throw new ArgumentException("Invalid Customer Id");
                var existing = _repository.GetById(id);

                if (existing == null)
                    throw new Exception("Customer not found");

                return _repository.Delete(id);
            }
        }
    }

