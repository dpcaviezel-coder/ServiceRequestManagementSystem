using System.Security.Cryptography.X509Certificates;

namespace ServiceRequestManagementSystem
{
    public class CustomerRepository
    {
        private readonly List<Customer> customerList = new();

        public void AddCustomer(Customer customer)
        {
            customerList.Add(customer);
        }

        public void RemoveCustomer(Customer customer)
        {
            customerList.Remove(customer);
        }

        public void UpdateCustomer(
            int id,
            string newName,
            string newEmail)
            {

            Customer? customer = GetCustomerById(id);

            if (customer == null)
            {
                Console.WriteLine("Customer not found.");
                return;
            }

            customer.Name = newName;
            customer.Email = newEmail;
        }

        public Customer? GetCustomerById(int id)
        {
            return customerList.FirstOrDefault(c => c.Id == id);
        }

        public IReadOnlyList<Customer> GetAllCustomers()
        {
            return customerList.AsReadOnly();
        }
    }
}
