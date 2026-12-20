using CrmApp.Models;

namespace CrmApp.Services;

public interface INoteService
{
    List<Note> GetAllNotes();
    void DeleteNote(int id);
    bool TryAddNote(Note note);
}
