using MakerNotes.Data;
using MakerNotes.Interfaces;
using MakerNotes.Repository;
using MakerNotes.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppContextDb>(options =>
{
    options.UseSqlite("Data Source=notes.db");
});

//Interfaces e serviços
builder.Services.AddScoped<INoteRepository, NotesRepository>();
builder.Services.AddScoped<INoteService, NoteService>();
builder.Services.AddHttpClient<IGrammarService, GrammarService>();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
