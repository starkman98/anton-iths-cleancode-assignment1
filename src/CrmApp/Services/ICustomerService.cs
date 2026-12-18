using CrmApp.Models;

namespace CrmApp.Services;

public interface ICustomerService
{
    List<Customer> GetAllCustomers();
    Customer? GetCustomerById(int id);
    void AddCustomer(Customer c);
    void UpdateCustomer(Customer c);
    void DeleteCustomer(int id);
    ArchiveResult ArchiveCustomer(int id);
    List<Customer> SearchCustomers(string search);
    double GetTotalValue();
    void SendWelcomeMail(Customer c);
    string CustomerStats();
    string ExportCsv();
}
