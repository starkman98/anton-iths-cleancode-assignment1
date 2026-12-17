using CrmApp.Models;
using CrmApp.Repositories;

namespace CrmApp.Services;

public class NoteService : INoteService
{
    private readonly INoteRepository _repo;

    public NoteService(INoteRepository repo)
    {
        _repo = repo;        
    }

    public void AddNote(Note n)
    {
        n.Id = _repo.GetAllNotes().Count + 1;
        _repo.AddNote(n);
    }

    public void DeleteNote(int id)
        => _repo.DeleteNote(id);

    public List<Note> GetAllNotes()
        => _repo.GetAllNotes();
}
