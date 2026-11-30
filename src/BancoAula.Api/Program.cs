using System.Text.Json.Serialization;
using BancoAula.Api.Data;
using BancoAula.Api.Middlewares;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<BancoContext>(opcoes =>
    opcoes.UseSqlServer(builder.Configuration.GetConnectionString("Padrao")));

// enums aparecem como texto no JSON (ex.: "Corrente" em vez de 0)
builder.Services.AddControllers()
    .AddJsonOptions(opcoes =>
        opcoes.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "BancoAula API",
        Version = "v1",
        Description = "Sistema de Gestão Bancária"
    });
});

var app = builder.Build();

// primeiro do pipeline para capturar erros de tudo que vem depois
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
