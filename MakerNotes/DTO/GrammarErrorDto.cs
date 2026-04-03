namespace MakerNotes.DTO;

public class GrammarErrorDto
{
    public string Message { get; set; } = string.Empty;
    public string ShortMessage { get; set; } = string.Empty;
    public string Context { get; set; } = string.Empty;
    public int Offset { get; set; }
    public int Length { get; set; }
    public List<string> Suggestions { get; set; } = new();
}


public class GrammarResponseDto
{
    public List<GrammarErrorDto> Errors { get; set; } = new();
}