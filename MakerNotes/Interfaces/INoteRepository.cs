using MakerNotes.Models;

namespace MakerNotes.Interfaces;

public interface INoteRepository
{
    Task<NoteModel> CreateNoteAsync(NoteModel note);
    Task<List<NoteModel>> GetAllAsync();
    Task<NoteModel?> GetByIdAsync(int id);

}
