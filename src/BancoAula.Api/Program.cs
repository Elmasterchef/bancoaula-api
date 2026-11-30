using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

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

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
