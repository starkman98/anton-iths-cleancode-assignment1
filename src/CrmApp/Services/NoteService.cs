using CrmApp.Models;
using CrmApp.Repositories;

namespace CrmApp.Services;

public class NoteService : INoteService
{
    private readonly INoteRepository _repo;
    private readonly ICustomerRepository _customerRepo;

    public NoteService(INoteRepository repo, ICustomerRepository customerRepo)
    {
        _repo = repo;
        _customerRepo = customerRepo;
    }

    public void DeleteNote(int id)
        => _repo.DeleteNote(id);

    public List<Note> GetAllNotes()
        => _repo.GetAllNotes();

    public bool TryAddNote(Note note)
    {
        if (string.IsNullOrWhiteSpace(note.Text) ||
            _customerRepo.GetCustomerById(note.CustomerId) is null)
                return false;

        _repo.AddNote(note);
        return true;
    }
}
