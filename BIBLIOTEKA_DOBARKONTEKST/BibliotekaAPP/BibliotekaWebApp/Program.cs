using Models;
using Microsoft.EntityFrameworkCore;
using BibliotekaWebApp.Utils;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<BibliotekaContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("BibliotekaCS"));
});

builder.Services.AddHostedService<RezervacijaBackgroundService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact",
        policy =>
        {
            policy
                .WithOrigins("http://localhost:5173")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

var app = builder.Build();

app.UseStaticFiles();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowReact");


//app.UseHttpsRedirection();


app.MapControllers();


app.Run();

public partial class Program { }

