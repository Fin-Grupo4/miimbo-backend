using Microsoft.EntityFrameworkCore;
using miimbo_backend.Data;
using miimbo_backend.Repositories;
using miimbo_backend.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<MiimboDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("MiimboBD")));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
