using CrmApp.Models;

namespace CrmApp.Repositories;

public interface ICustomerRepository
{
    List<Customer> GetAllCustomers();
    Customer? GetCustomerById(int id);
    void AddCustomer(Customer c);
    void DeleteCustomer(int id);
    List<Customer> SearchCustomers(string search);
}
