using MakerNotes.DTO;
using MakerNotes.Models;

namespace MakerNotes.Mappers;

public static class NoteMapper
{
    public static NoteModel ToNoteModel(this NoteReqDto noteDto)
    {
        return new NoteModel
        {
            Title = noteDto.Title,
            Content = noteDto.Content
        };
    }

    public static NoteDtoRes ToNotesDto(this NoteModel noteModel)
    {
        return new NoteDtoRes
        {
            Id = noteModel.Id,
            Title = noteModel.Title,
            Content = noteModel.Content
        };
    }
}
