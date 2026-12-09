
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using MMLib.SwaggerForOcelot.DependencyInjection;
using MMLib.SwaggerForOcelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// 1. Load Ocelot configuration
builder.Configuration.AddJsonFile(
    "ocelot.json",
    optional: false,
    reloadOnChange: true
);

// 2. Register Swagger aggregation
builder.Services.AddSwaggerForOcelot(builder.Configuration);

// 3. Register Ocelot
builder.Services.AddOcelot(builder.Configuration);

// 4. CORS for React frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactClient", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// 5. CORS
app.UseCors("ReactClient");

// 6. Root URL redirect
app.MapGet("/", () =>
    Results.Redirect("/swagger/index.html"));

// 7. Combined Swagger UI
app.UseSwaggerForOcelotUI(options =>
{
    options.PathToSwaggerGenerator = "/swagger/docs";
});

// 8. Ocelot middleware
await app.UseOcelot();

app.Run();
