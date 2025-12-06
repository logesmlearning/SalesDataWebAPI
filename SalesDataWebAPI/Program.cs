using Microsoft.EntityFrameworkCore;
using SalesDataWebAPI;
using SalesDataWebAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


var conString = builder.Configuration.GetConnectionString("DefaultConnection") ??
    throw new InvalidOperationException("Connection string 'ApplicationDbContext'" +
   " not found.");
builder.Services.AddDbContext<ApplicationDBContext>(options =>
    options.UseSqlServer(conString));


builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<ISalesCSVDataService, SalesCSVDataService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
