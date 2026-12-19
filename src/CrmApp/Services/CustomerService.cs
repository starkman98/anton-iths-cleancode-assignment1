using CrmApp.Models;
using CrmApp.Repositories;

namespace CrmApp.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repo;
    private readonly INoteRepository _noteRepo;

    public CustomerService(ICustomerRepository repo, INoteRepository noteRepo)
    {
        _repo = repo;
        _noteRepo = noteRepo;
    }

    public void AddCustomer(Customer c)
    {
        if (_repo.GetAllCustomers().Any(x => x.Email == c.Email))
            throw new InvalidOperationException("E-post finns redan");

        c.Id = _repo.GetAllCustomers().Count + 1;
        _repo.AddCustomer(c);
    }

    public ArchiveResult ArchiveCustomer(int id) =>
        _repo.GetCustomerById(id)?.TryArchive() switch
        {
            true => ArchiveResult.Archived,
            false => ArchiveResult.NotAllowed,
            null => ArchiveResult.NotFound
        };

    public string CustomerStats()
    {
        int a = 0, b = 0, d = 0;
        double sa = 0, sb = 0, sd = 0;
        foreach (var x in _repo.GetAllCustomers())
        {
            if (x.Status == "Active") { a++; sa += x.DealValue; }
            else if (x.Status == "Lead") { b++; sb += x.DealValue; }
            else if (x.Status == "Lost") { d++; sd += x.DealValue; }
        }
        string r = "";
        if (a > 0) r += "Active: " + a + " st, snitt " + sa / a + "\n";
        if (b > 0) r += "Lead: " + b + " st, snitt " + sb / b + "\n";
        if (d > 0) r += "Lost: " + d + " st, snitt " + sd / d + "\n";
        Console.WriteLine(r);
        return r;
    }

    public void DeleteCustomer(int id)
    {
        _noteRepo.DeleteNotesForCustomer(id);
        _repo.DeleteCustomer(id);
    }

    public string ExportCsv()
    {
        var s = "id;namn;epost\n";
        foreach (var c in _repo.GetAllCustomers())
            s += c.Id + ";" + c.Name + ";" + c.Email + "\n";
        return s;
    }

    public List<Customer> GetAllCustomers()
        => _repo.GetAllCustomers();

    public Customer? GetCustomerById(int id)
        => _repo.GetCustomerById(id);

    public double GetTotalValue()
        => _repo.GetAllCustomers().Sum(c => c.DealValue);

    public List<Customer> SearchCustomers(string search)
        => _repo.SearchCustomers(search);

    public void SendWelcomeMail(Customer c)
        => Console.WriteLine("Skickar mejl till " + c.Email + ": Välkommen " + c.Name);

    public void UpdateCustomer(Customer c)
    {
        var old = _repo.GetCustomerById(c.Id);
        if (old == null) return;
        if (c.Email.Contains("@") == false)
            throw new InvalidOperationException("Ogiltig e-post");
        if (c.Name == "")
            throw new InvalidOperationException("Namn saknas");
        old.Name = c.Name;
        old.Email = c.Email;
        old.Company = c.Company;
        old.DealValue = c.DealValue;
    }
}
