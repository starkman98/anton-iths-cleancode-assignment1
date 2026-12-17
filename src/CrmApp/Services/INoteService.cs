using CrmApp.Models;

namespace CrmApp.Services;

public interface INoteService
{
    List<Note> GetAllNotes();
    void AddNote(Note n);
    void DeleteNote(int id);
}
