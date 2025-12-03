using CartinhaPapaiNoel.Application.Service;
using CartinhaPapaiNoel.Data.Repository;
using CartinhaPapaiNoel.Domain.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- INJEÇÃO DE DEPENDÊNCIA ---
builder.Services.AddScoped<ICartinhaRepository, CartinhaRepository>();
builder.Services.AddScoped<ICartinhaService, CartinhaService>();
// ------------------------------

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();