using CrmApp.Models;
using CrmApp.Repositories;
using CrmApp.Services;

namespace CrmApp.Tests;

[Collection("Store")]
public class CustomerServiceTests
{
    private readonly CustomerService _sut;
    private readonly Store _store;

    public CustomerServiceTests()
    {
        _store = new Store
        {
            Customers = new List<Customer>
            {
                new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB", DealValue = 1250.10 },
                new PremiumCustomer { Id = 2, Name = "Bo Testsson", Email = "bo@example.test", Company = "Testbolaget", Type = "Premium", DealValue = 980.20 }
            },
            Notes = new List<Note>()
        };

        var repo = new InMemoryCrmRepository(_store);
        _sut = new CustomerService(repo, repo);
    }

    [Theory]
    [InlineData("testbolaget")]
    [InlineData("Testbolaget")]
    public void Search_finds_customer_by_company(string search)
    {
        var result = _sut.SearchCustomers(search);

        Assert.Single(result);
    }

    [Theory]
    [InlineData("Anna")]
    [InlineData("anna")]
    public void Search_finds_customer_by_name_in_any_case(string search)
    {
        var result = _sut.SearchCustomers(search);

        Assert.Single(result);
    }

    [Fact]
    public void Add_after_delete_does_not_reuse_the_deleted_customers_id()
    {
        var fist = new Customer { Name = "First", Email = "first@example.com" };
        _sut.AddCustomer(fist);
        _sut.DeleteCustomer(fist.Id);

        var second = new Customer { Name = "Second", Email = "second@example.com" };
        _sut.AddCustomer(second);

        Assert.NotEqual(fist.Id, second.Id);
    }

    [Fact]
    public void Add_gives_every_customer_a_unique_id()
    {
        _sut.DeleteCustomer(1);
        _sut.AddCustomer(new Customer { Name = "Erik", Email = "erik@example.test" });
        _sut.AddCustomer(new Customer { Name = "Frida", Email = "frida@example.test" });

        var ids = _sut.GetAllCustomers().Select(c => c.Id).ToList();

        Assert.Equal(ids.Count, ids.Distinct().Count());
    }

    [Fact]
    public void Archive_sets_standard_customer_status_to_archived()
    {
        _sut.ArchiveCustomer(1);

        var customer = Assert.IsType<Customer>(_sut.GetCustomerById(1));
        Assert.Equal("Arkiverad", customer.Status);
    }


    [Fact]
    public void Archive_leaves_premium_customer_status_unchanged()
    {
        var customer = Assert.IsType<PremiumCustomer>(_sut.GetCustomerById(2));
        var originalStatus = customer.Status;

        _sut.ArchiveCustomer(2);

        var storedCustomer = Assert.IsType<PremiumCustomer>(_sut.GetCustomerById(2));
        Assert.Equal(originalStatus, storedCustomer.Status);
        var result = _sut.ArchiveCustomer(2);
        Assert.Equal(ArchiveResult.NotAllowed, result);
    }

    [Fact]
    public void Total_value_is_the_sum_of_all_deals()
    {
        var total = _sut.GetTotalValue();

        Assert.Equal(2230.3, total);
    }

    [Fact]
    public void Delete_customer_also_deletes_its_notes()
    {
        _store.Notes.Add(new Note { Id = 1, CustomerId = 1, Text = "Annas anteckning" });
        _store.Notes.Add(new Note { Id = 2, CustomerId = 2, Text = "Bos anteckning" });

        _sut.DeleteCustomer(1);

        Assert.Null(_sut.GetCustomerById(1));
        var remainingNote = Assert.Single(_store.Notes);
        Assert.Equal(2, remainingNote.CustomerId);
    }
}
