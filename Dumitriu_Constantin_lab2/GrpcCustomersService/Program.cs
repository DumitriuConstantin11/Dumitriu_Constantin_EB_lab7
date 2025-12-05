using GrpcCustomersService.Services;
using Microsoft.EntityFrameworkCore;
using Dumitriu_Constantin_lab2.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<Dumitriu_Constantin_lab2Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Dumitriu_Constantin_lab2Context")));

// Add services to the container.
builder.Services.AddGrpc();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<GrpcCRUDService>();
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();
