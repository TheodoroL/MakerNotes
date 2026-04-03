using System.ComponentModel.DataAnnotations.Schema;

namespace MakerNotes.Models;

[Table("Notes")]
public class NoteModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

}
