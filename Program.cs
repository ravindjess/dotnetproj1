var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

// Add a simple root endpoint
app.MapGet("/", () => 
{
    return Results.Json(new 
    { 
        message = "Welcome to Hello World API", 
        endpoints = new 
        {
            hello = "/api/helloworld",
            health = "/api/helloworld/health"
        },
        timestamp = DateTime.UtcNow
    });
});

app.Run();