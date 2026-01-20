using InsuranceClaimAPI.Data;
using InsuranceClaimAPI.Repositories;
using InsuranceClaimAPI.Repositories.Interfaces;
using InsuranceClaimAPI.Services;
using InsuranceClaimAPI.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<DbConnectionFactory>();

builder.Services.AddScoped<IClaimRepository, ClaimRepository>();
builder.Services.AddScoped<IClaimService, ClaimService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();

/*

Microsoft.Extensions.Configuration.Json
*/