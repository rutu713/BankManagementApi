using BankManagementApi.Model;
using BankManagementApi.Repositories.Defination;

namespace BankManagementApi.Repositories.Implementation
{
    public class CustomerRepo : ICustomerRepo
    {
        private static List<Customer> customers = new List<Customer>();

       
        public List<Customer> GetAll()
        {
            return customers;
        }

      
        public Customer GetById(int id)
        {
            return customers.FirstOrDefault(x => x.CustomerId == id);
        }

        
        public Customer Add(Customer customer)
        {
            customer.CustomerId = customers.Count + 1; 
            customers.Add(customer);
            return customer;
        }

       
        public Customer Update(Customer customer)
        {
            var existing = customers.FirstOrDefault(x => x.CustomerId == customer.CustomerId);

            if (existing != null)
            {
                existing.Name = customer.Name;
                existing.Email = customer.Email;
            }

            return existing;
        }

       
        public bool Delete(int id)
        {
            var customer = customers.FirstOrDefault(x => x.CustomerId == id);

            if (customer != null)
            {
                customers.Remove(customer);
                return true;
            }

            return false;
        }
    }
}