using EcoTrackAPI.Data;
using EcoTrackAPI.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar Banco de Dados
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Injeção de Dependência (Repositories)
builder.Services.AddScoped<IRecursoRepository, RecursoRepository>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

try
{
    app.MapControllers();
}
catch (System.Reflection.ReflectionTypeLoadException ex)
{
    // ISSO VAI MOSTRAR O ERRO REAL NO CONSOLE
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("ERRO DETALHADO DE CARREGAMENTO:");
    foreach (var loaderException in ex.LoaderExceptions)
    {
        if (loaderException != null)
        {
            Console.WriteLine($"- {loaderException.Message}");
        }
    }
    Console.ResetColor();
    throw; // Para o programa aqui para você ler
}

app.Run();

app.Run();