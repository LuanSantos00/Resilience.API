var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/fail", () =>
{
    return Results.StatusCode(500);
});

app.MapGet("/slow", async () =>
{
    Console.WriteLine($"Endpoint chamado: {DateTime.Now}");

    await Task.Delay(10000);

    return Results.Ok();
});



app.Run();

