using MakerNotes.DTO;

namespace MakerNotes.Interfaces;

public interface IGrammarService
{
    Task<GrammarResponseDto> CheckAsync(string text);
}
