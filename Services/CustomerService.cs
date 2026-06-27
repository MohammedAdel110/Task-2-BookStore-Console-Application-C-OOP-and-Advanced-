using BookStoreApp.Domain;
using BookStoreApp.Repositories;

namespace BookStoreApp.Services;

public class CustomerService
{
    private readonly IRepository<Customer> _customerRepo;

    public CustomerService(IRepository<Customer> customerRepo)
    {
        _customerRepo = customerRepo;
    }

    public void AddCustomer(Customer customer) => _customerRepo.Add(customer);
    public IEnumerable<Customer> GetAllCustomers() => _customerRepo.GetAll();
}
