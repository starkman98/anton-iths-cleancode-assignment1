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

    public bool AddNote(Note n)
     => TryAddNote(n);


    public void DeleteNote(int id)
        => _repo.DeleteNote(id);

    public List<Note> GetAllNotes()
        => _repo.GetAllNotes();

    public bool TryAddNote(Note note)
    {
        if (string.IsNullOrWhiteSpace(note.Text))
            return false;

        _repo.AddNote(note);
        return true;
    }
}
