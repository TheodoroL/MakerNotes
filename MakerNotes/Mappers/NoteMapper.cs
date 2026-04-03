using MakerNotes.DTO;
using MakerNotes.Models;

namespace MakerNotes.Mappers;

public static class NoteMapper
{
    public static NoteModel ToNoteModel(this NoteDto noteDto)
    {
        return new NoteModel
        {
            Title = noteDto.Title,
            Content = noteDto.Content
        };
    }

    public static NoteDto ToNotesDto(this NoteModel noteModel)
    {
        return new NoteDto
        {
            Title = noteModel.Title,
            Content = noteModel.Content
        };
    }
}
