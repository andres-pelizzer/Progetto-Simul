using Academy.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AcademyDbContext>(o =>
    o.UseSqlite("Data Source=academy.db"));

// il client Blazor gira su un'altra porta: senza CORS le chiamate falliscono
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .WithOrigins("http://localhost:5289", "https://localhost:7206")
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

// seed all'avvio
using (var scope = app.Services.CreateScope())
    DbSeeder.Seed(scope.ServiceProvider.GetRequiredService<AcademyDbContext>());

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();
app.MapControllers();

app.Run();