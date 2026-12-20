using CrmApp.Models;
using CrmApp.Repositories;
using CrmApp.Services;

namespace CrmApp.Tests;


public class NoteServiceTests
{
    private readonly NoteService _sut;
    private readonly Store _store;

    public NoteServiceTests()
    {
        _store = new Store
            {
                Customers = [ new Customer { Id = 0, Company = "Test", Email = "test@example.com", Name = "test" }],
                Notes = []
            };

        var repo = new InMemoryCrmRepository(_store);
        _sut = new NoteService(repo, repo);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_invalid_note_fails(string text)
    {
        var note = new Note { Id = 1, Text = text };
        _sut.TryAddNote(note);

        Assert.Empty(_store.Notes);
    }

    [Theory]
    [InlineData("Test valid note")]
    [InlineData(" Another valid note ")]
    public void Create_valid_note_succeeds(string text)
    {
        var note = new Note { Id = 1, CustomerId = 0, Text = text };
        _sut.TryAddNote(note);

        Assert.NotEmpty(_store.Notes);
    }

    [Fact]
    public void Create_note_for_non_existing_customer_fails()
    {
        var note = new Note { CustomerId = 1, Text = "Test" };
        _sut.TryAddNote(note);
        Assert.Empty(_store.Notes);
    }
}
