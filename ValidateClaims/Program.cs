using ValidateClaims.Models;
using ValidateClaims.Services;
using ValidateClaims.Services.interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddTransient<IClaimService, ClaimService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/claims/validate", (List<Claim> claims, IClaimService claimService) =>
{
    var claimSummary = claimService.ValidateClaims(claims);
    return claimSummary;
});
app.Run();

