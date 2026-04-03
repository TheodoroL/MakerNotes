using MakerNotes.DTO;
using MakerNotes.Interfaces;
using MakerNotes.Mappers;
using Microsoft.AspNetCore.Mvc;

namespace MakerNotes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotesController : ControllerBase
    {
        private readonly INoteService _noteService;

        public NotesController(INoteService noteService)
        {
            _noteService = noteService;
        }

        [HttpGet]
        public async Task<IActionResult> GetTaskAll()
        {
            var listNotes = await _noteService.GetAllAsync();

            return Ok(listNotes.Select(n => n.ToNotesDto()));
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] NoteReqDto note)
        {
            try
            {
                var createdNote = await _noteService.CreateAsync(note.ToNoteModel());

                return CreatedAtAction(
                    nameof(GetByIdNote),
                    new { id = createdNote.Id },
                    createdNote.ToNotesDto()
                );
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);

            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdNote([FromRoute] int id)
        {
            var note = await _noteService.GetByIdAsync(id);

            if (note is null) return NotFound();

            return Ok(note.ToNotesDto());
        }

        [HttpGet]
        [Route("render/{id}")]
        public async Task<IActionResult> GetByIdNoteRender([FromRoute] int id)
        {
            try
            {
                var note = await _noteService.RenderAsync(id);
                return Ok(note);
            }

            catch (Exception)
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("{id}/grammar")]
        public async Task<IActionResult> GetByIdNoteGrammar([FromRoute] int id)
        {
            try
            {
                var note = await _noteService.CheckGrammarAsync(id);
                return Ok(note);
            }
            catch (Exception)
            {
                return NotFound();
            }
        }
    }

}