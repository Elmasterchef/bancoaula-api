using System.Globalization;
using System.Text.Json.Serialization;
using BancoAula.Api.Data;
using BancoAula.Api.Middlewares;
using BancoAula.Api.Repositories;
using BancoAula.Api.Repositories.Interfaces;
using BancoAula.Api.Services;
using BancoAula.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

// valores nas mensagens formatados no padrão brasileiro (1.234,56), em qualquer máquina
CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("pt-BR");

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<BancoContext>(opcoes =>
    opcoes.UseSqlServer(builder.Configuration.GetConnectionString("Padrao")));

// Repositories
builder.Services.AddScoped<IAgenciaRepository, AgenciaRepository>();
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IContaRepository, ContaRepository>();
builder.Services.AddScoped<ITransacaoRepository, TransacaoRepository>();
builder.Services.AddScoped<IEmprestimoRepository, EmprestimoRepository>();
builder.Services.AddScoped<ICartaoRepository, CartaoRepository>();

// Services
builder.Services.AddScoped<IAgenciaService, AgenciaService>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IContaService, ContaService>();
builder.Services.AddScoped<IMovimentacaoService, MovimentacaoService>();
builder.Services.AddScoped<IEmprestimoService, EmprestimoService>();
builder.Services.AddScoped<ICartaoService, CartaoService>();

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
