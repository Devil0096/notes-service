using Microsoft.EntityFrameworkCore;
using NotesApi;

var builder = WebApplication.CreateBuilder(args);

// Берем строку подключения из переменных окружения (ее мы передадим через Docker Compose)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Host=localhost;Database=app;Username=postgres;Password=1234";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

// Автоматически создаем базу данных при старте (если ее нет)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated(); // Создаст таблицы
}

// CRUD Endpoints
app.MapGet("/notes", async (AppDbContext db) => await db.Notes.ToListAsync());

app.MapGet("/notes/{id}", async (int id, AppDbContext db) => 
    await db.Notes.FindAsync(id) is Note note ? Results.Ok(note) : Results.NotFound());

app.MapPost("/notes", async (Note note, AppDbContext db) =>
{
    db.Notes.Add(note);
    await db.SaveChangesAsync();
    return Results.Created($"/notes/{note.Id}", note);
});

app.MapPut("/notes/{id}", async (int id, Note inputNote, AppDbContext db) =>
{
    var note = await db.Notes.FindAsync(id);
    if (note is null) return Results.NotFound();
    note.Title = inputNote.Title;
    note.Content = inputNote.Content;
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/notes/{id}", async (int id, AppDbContext db) =>
{
    var note = await db.Notes.FindAsync(id);
    if (note is null) return Results.NotFound();
    db.Notes.Remove(note);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapGet("/health", () => "OK");

app.Run();