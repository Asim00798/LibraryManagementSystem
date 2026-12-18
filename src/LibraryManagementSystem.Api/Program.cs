using LibraryManagementSystem.Api;
using LibraryManagementSystem.Api.Extensions;
using LibraryManagementSystem.Api.Middlewares;
using LibraryManagementSystem.Api.Seeder;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Add Swagger/OpenAPI support
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHostServices(builder.Configuration);
builder.Services.AddApiServices(builder.Configuration);
var app = builder.Build();

// -----------------------------
// Seed runtime data
// -----------------------------
using (var scope = app.Services.CreateScope())
{
    var scopedServices = scope.ServiceProvider;
    await StartupSeeder.SeedAsync(scopedServices);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // default: /swagger
}
// -----------------------------
// Middleware
// -----------------------------
app.UseHttpsRedirection();
app.UseGlobalExceptionHandler();
app.UseCorrelationId();

app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();