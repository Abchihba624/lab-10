var builder = WebApplication.CreateBuilder(args);

// Добавляем сервисы
builder.Services.AddControllers();

var app = builder.Build();

// Настройка pipeline
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();