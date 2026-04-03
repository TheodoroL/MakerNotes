using MakerNotes.DTO;
using MakerNotes.Helpers;
using MakerNotes.Interfaces;
using MakerNotes.Models;

namespace MakerNotes.Services;

public class NoteService : INoteService
{
    private readonly INoteRepository _repository;
    private readonly IGrammarService _grammarService;

    public NoteService(INoteRepository repository, IGrammarService grammarService)
    {
        _repository = repository;
        _grammarService = grammarService;
    }

    public async Task<GrammarResponseDto> CheckGrammarAsync(int id)
    {
        var note = await GetByIdAsync(id);
        if (note is null) throw new Exception("Note not found");

        var plainText = MarkdownHelper.ToPlainText(note.Content);

        return await _grammarService.CheckAsync(plainText);
    }

    public Task<NoteModel> CreateAsync(NoteModel note)
    {
        return _repository.CreateNoteAsync(note);
    }

    public Task<List<NoteModel>> GetAllAsync()
    {
        return _repository.GetAllAsync();
    }

    public Task<NoteModel?> GetByIdAsync(int id)
    {
        return _repository.GetByIdAsync(id);
    }

    public async Task<string> RenderAsync(int id)
    {
        var note = await _repository.GetByIdAsync(id);

        if (note is null) throw new Exception("Note not found");

        return MarkdownHelper.ToHtml(note.Content);

    }
}
