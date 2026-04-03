using MakerNotes.Models;
using Microsoft.EntityFrameworkCore;

namespace MakerNotes.Data;

public class AppContextDb : DbContext
{
    public AppContextDb(DbContextOptions options) : base(options)
    {
    }

    public DbSet<NoteModel> Notes { get; set; }
}
