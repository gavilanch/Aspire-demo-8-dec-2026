using WebAPI2.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.AddSqlServerDbContext<ApplicationDbContext>("WebAPIDB");
builder.EnrichSqlServerDbContext<ApplicationDbContext>();
builder.AddRedisOutputCache("redis");


builder.AddServiceDefaults();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseOutputCache();

app.MapGet("/people", async (ApplicationDbContext context, CancellationToken cancellationToken) =>
{
    var people = await context.People.ToListAsync(cancellationToken);
    return Results.Ok(people);
}).CacheOutput();

app.MapDefaultEndpoints();

app.Run();

