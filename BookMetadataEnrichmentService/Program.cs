using BookMetadataEnrichmentService.Services;
using Microsoft.Extensions.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Регистрация HttpClient с именованным клиентом для Google Books API
builder.Services.AddHttpClient("GoogleBooksClient", client =>
{
    var baseUrl = builder.Configuration.GetSection("ExternalApis:GoogleBooks:BaseUrl").Value;
    if (!string.IsNullOrEmpty(baseUrl))
    {
        client.BaseAddress = new Uri(baseUrl);
    }
});

// Регистрация сервиса обогащения
builder.Services.AddScoped<IMetadataService, MetadataService>();

// --- Добавлены сервисы для Swagger ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "BookMetadataEnrichmentService", Version = "v1" });
});
// --- Конец добавления Swagger ---

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) // Swagger UI обычно включается только в Development
{
    app.UseSwagger();      // Включает middleware для обслуживания JSON документа
    app.UseSwaggerUI();    // Включает middleware для UI
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();