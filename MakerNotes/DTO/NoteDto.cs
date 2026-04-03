using System.ComponentModel.DataAnnotations;

namespace MakerNotes.DTO;

public class NoteReqDto
{
    [Required]
    [MinLength(3)]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MinLength(6)]
    [MaxLength(255)]
    public string Content { get; set; } = string.Empty;
}

public class NoteDtoRes
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;
}
