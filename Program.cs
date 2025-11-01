using Microsoft.EntityFrameworkCore;
using testecsharp.Context;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Adicionando as string de conexao do appsettings.json no construtor da agendaContext
// Ela herda esse construtor do MySQL EntityFramework | Entidade = classe que existe no programa e no DB
builder.Services.AddDbContext<AgendaContext>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("ConexaoPadrao")));




builder.Services.AddControllers();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
