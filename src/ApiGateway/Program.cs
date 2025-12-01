using ApiGateway.Extensions;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// -----------------------
// Load Ocelot configuration
// -----------------------
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

// -----------------------
// Register Ocelot & Delegating Handlers
// -----------------------
builder.Services.AddOcelot()
       .AddDelegatingHandler<LoggingHandler>(true);

// -----------------------
// Add CORS
// -----------------------
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .AllowAnyOrigin();
    });
});

// -----------------------
// Add controllers for health check
// -----------------------
builder.Services.AddControllers();

var app = builder.Build();

// -----------------------
// Middleware pipeline
// -----------------------
app.UseCors();
app.UseRouting();
app.UseAuthorization();

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
app.MapControllers();
app.MapWhen(
    context => context.Request.Path.StartsWithSegments("/api"),
    subApp =>
    {
        subApp.UseOcelot().Wait();
    }
);
app.Run();
