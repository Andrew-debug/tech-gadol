var builder = WebApplication.CreateBuilder(args);

// ===== Service Registration =====
// Register MVC controllers for dependency injection
builder.Services.AddControllers();

// Register ProductLookupService as singleton
// Singleton pattern is appropriate because:
// 1. Product data doesn't change during request lifecycle
// 2. FrozenDictionary is thread-safe for concurrent access
// 3. Single instance saves memory for large product sets
builder.Services.AddSingleton<ProductLookupService>();

// Register OpenAPI/Swagger documentation (optional in production)
builder.Services.AddOpenApi();

var app = builder.Build();

// Force ProductLookupService initialization at startup to fail fast if data file is missing
app.Services.GetRequiredService<ProductLookupService>();

// ===== Middleware Configuration =====

// Enable Swagger documentation in development
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Note: HTTPS redirection disabled for local testing
// Uncomment for production: app.UseHttpsRedirection();

// ===== CORS Configuration =====
// Allow frontend (http://localhost:3000) to make cross-origin requests
// This must be registered BEFORE routing and endpoints
app.UseCors(policy => policy
    .WithOrigins("http://localhost:3000")
    .AllowAnyMethod()
    .AllowAnyHeader());

// ===== Endpoint Mapping =====
// Map all controller routes (TradeController endpoints)
app.MapControllers();

app.Run();