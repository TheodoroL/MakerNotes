using MakerNotes.DTO;
using MakerNotes.Models;

namespace MakerNotes.Interfaces;

public interface INoteService
{
    Task<NoteModel> CreateAsync(NoteModel note);
    Task<List<NoteModel>> GetAllAsync();
    Task<NoteModel?> GetByIdAsync(int id);
    Task<string> RenderAsync(int id);
    Task<GrammarResponseDto> CheckGrammarAsync(int id);

}
