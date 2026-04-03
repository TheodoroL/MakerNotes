using MakerNotes.Data;
using MakerNotes.Interfaces;
using MakerNotes.Models;
using Microsoft.EntityFrameworkCore;

namespace MakerNotes.Repository;

public class NotesRepository : INoteRepository
{
    private readonly AppContextDb _db;

    public NotesRepository(AppContextDb db)
    {
        _db = db;
    }

    public async Task<NoteModel> CreateNoteAsync(NoteModel note)
    {
        await _db.AddAsync(note);
        await _db.SaveChangesAsync();
        return note;
    }

    public async Task<List<NoteModel>> GetAllAsync()
    {
        return await _db.Notes.ToListAsync();
    }

    public async Task<NoteModel?> GetByIdAsync(int id)
    {
        return await _db.Notes.FirstOrDefaultAsync(n => n.Id == id);
    }
}
