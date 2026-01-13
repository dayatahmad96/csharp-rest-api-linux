var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Enable Swagger
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "SimpleRestApi v1");
    c.RoutePrefix = "swagger";
});

app.UseHttpsRedirection();

// Health check
app.MapGet("/health", () => Results.Ok(new
{
    status = "ok",
    service = "SimpleRestApi"
}));

// Sample GET
app.MapGet("/api/time", () =>
{
    return Results.Ok(new
    {
        serverTime = DateTime.UtcNow,
        timezone = "UTC"
    });
});

// Sample POST
app.MapPost("/api/echo", (object payload) =>
{
    return Results.Ok(new
    {
        message = "Received payload",
        data = payload
    });
});

app.Run();
