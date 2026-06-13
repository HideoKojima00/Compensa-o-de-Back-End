using Desenvolvimento_de_API_de_Musicas.Interfaces;
using Desenvolvimento_de_API_de_Musicas.Models;
using Desenvolvimento_de_API_de_Musicas.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTudo",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

// DbContext
builder.Services.AddDbContext<MusicasDBContext>(options =>
    options.UseSqlServer(
        "Server=(localdb)\\MSSQLLocalDB;Database=MusicasDB;Trusted_Connection=True;TrustServerCertificate=True;"));

// Injeção de Dependência
builder.Services.AddScoped<IMusicaRepository, MusicaRepository>();

var app = builder.Build();

// Swagger
app.UseSwagger();
app.UseSwaggerUI();

// Cors
app.UseCors("PermitirTudo");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();