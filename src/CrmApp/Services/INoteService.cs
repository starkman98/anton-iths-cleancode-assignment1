using CrmApp.Models;

namespace CrmApp.Services;

public interface INoteService
{
    List<Note> GetAllNotes();
    bool AddNote(Note n);
    void DeleteNote(int id);
    bool TryAddNote(Note note);
}
