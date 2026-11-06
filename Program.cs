var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Наш endpoint по теме "Сервис заметок"
app.MapGet("/notes", () => new[] 
{
    new { Id = 1, Title = "Купить хлеб", Content = "Не забыть про молоко" },
    new { Id = 2, Title = "Сделать лабу по Docker", Content = "Написать Dockerfile" }
});

// Endpoint для проверки жизнеспособности
app.MapGet("/health", () => "OK");

app.Run();