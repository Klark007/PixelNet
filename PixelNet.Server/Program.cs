using Microsoft.EntityFrameworkCore;
using PixelNet.Shared;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<PixelDB>(opt => opt.UseInMemoryDatabase("PixelDB"));

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// db passed bc registered earlier
app.MapGet("/images", async (PixelDB db) => await db.Images.ToListAsync()); // async bc query might take a while

app.MapGet("/images/{id}", async (int id, PixelDB db) =>
    (await db.Images.FindAsync(id) is ImageData image)
        ? Results.Ok(image)
        : Results.NotFound() // 404 response
);

app.MapPost("/images", async (ImageData image, PixelDB db) =>
{
    image = image with { Id = 0 }; // records are immutable
    db.Images.Add(image);
    await db.SaveChangesAsync();
    return Results.Created("/images/{image.id}", image);
});

app.MapStaticAssets(); // serves static assets such as css and js
app.MapFallbackToFile("index.html"); // use index.html for address such as /

app.Run();
