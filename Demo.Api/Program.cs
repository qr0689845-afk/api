using Demo.Api.Data;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);
// Esto busca automáticamente el archivo correcto (normal si estás en PC, Production si estás en la nube)
var connectionString = builder.Configuration.GetConnectionString("CadenaSQL");

//builder.Services.AddDbContext<DbContext>(options =>
    //options.UseSqlServer(connectionString));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<DemoDbContext>(x =>
{
    var connectionString = builder.Configuration.GetConnectionString("CadenaSQL");
    x.UseSqlServer(connectionString);
});

builder.Services.AddEndpointsApiExplorer(); // <-- Agrega esta
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    // Si usas .NET 9 (OpenApi), esto ya debería estar
    app.UseSwagger();
    app.UseSwaggerUI(); // <-- ESTA LÍNEA ES LA QUE GENERA LA PÁGINA AZUL
}

app.Run();
