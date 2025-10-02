using Microsoft.EntityFrameworkCore;
using Mottu.PatioAPI.Data;
using Mottu.PatioAPI.Interfaces;
using Mottu.PatioAPI.Repository;
using Mottu.PatioAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Controllers e Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseOracle(builder.Configuration.GetConnectionString("OracleConnection")));

// Repositório genérico
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Serviços
builder.Services.AddScoped<IMotoService, MotoService>();
builder.Services.AddScoped<IPessoaService, PessoaService>();
builder.Services.AddScoped<IMovimentacaoService, MovimentacaoService>();

// CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Criar banco automaticamente
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        await context.Database.EnsureCreatedAsync();
        Console.WriteLine("✅ Banco de dados criado/atualizado com sucesso!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Erro ao criar banco: {ex.Message}");
    }
}

// Swagger
app.UseSwagger();
app.UseSwaggerUI();

// CORS
app.UseCors();

// Authorization
app.UseAuthorization();

// Map Controllers
app.MapControllers();

Console.WriteLine("🚀 API rodando! Acesse: http://localhost:5000/swagger");
app.Run();