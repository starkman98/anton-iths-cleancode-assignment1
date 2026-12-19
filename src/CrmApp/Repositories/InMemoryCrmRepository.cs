using CrmApp.Models;

namespace CrmApp.Repositories;

public class InMemoryCrmRepository : ICustomerRepository, INoteRepository
{
    private readonly Store _store;

    public InMemoryCrmRepository(Store store)
    {
        _store = store;
    }
    public void AddCustomer(Customer c)
    {
        c.Id = _store.NextCustomerId();
        _store.Customers.Add(c);
    }

    public void DeleteCustomer(int id)
        => _store.Customers.Remove(GetCustomerById(id)!);

    public List<Customer> GetAllCustomers()
        => _store.Customers.ToList();

    public Customer? GetCustomerById(int id)
        => _store.Customers.FirstOrDefault(c => c.Id == id);

    public List<Customer> SearchCustomers(string search)
        => _store.Customers.
        Where(c => c.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
        || c.Company.Contains(search, StringComparison.OrdinalIgnoreCase))
        .ToList();

    public void AddNote(Note n)
    {
        n.Id = _store.NextNoteId();
        _store.Notes.Add(n);
    }

    public List<Note> GetAllNotes()
        => _store.Notes.ToList();

    public void DeleteNote(int id)
        => _store.Notes.Remove(_store.Notes.FirstOrDefault(n => n.Id == id)!);

    public void DeleteNotesForCustomer(int customerId)
        => _store.Notes.RemoveAll(note => note.CustomerId == customerId);
}
