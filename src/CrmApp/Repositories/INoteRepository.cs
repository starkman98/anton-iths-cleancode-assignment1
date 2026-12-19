using CrmApp.Models;

namespace CrmApp.Repositories;

public interface INoteRepository
{
    public List<Note> GetAllNotes();
    void AddNote(Note n);
    void DeleteNote(int id);
    void DeleteNotesForCustomer(int customerId);
}
