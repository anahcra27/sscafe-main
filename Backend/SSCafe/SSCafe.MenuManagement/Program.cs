
using Microsoft.EntityFrameworkCore;

using SSCafe.MenuManagement.Application.RepositoryInterfaces;
using SSCafe.MenuManagement.Application.Services;

using SSCafe.MenuManagement.Infrastructure.Data;
using SSCafe.MenuManagement.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// 1. Add Controllers
builder.Services.AddControllers();

// 2. Configure Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. PostgreSQL Database Connection
builder.Services.AddDbContext<MenuManagementDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("MenuDbConnection")));

// 4. Register Repositories
builder.Services.AddScoped<IMenuCategoryRepository, MenuCategoryRepository>();
builder.Services.AddScoped<IMenuItemRepository, MenuItemRepository>();
builder.Services.AddScoped<IHeroBannerRepository, HeroBannerRepository>();
builder.Services.AddScoped<IAboutUsRepository, AboutUsRepository>();
builder.Services.AddScoped<IAboutFeatureRepository, AboutFeatureRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();

// 5. Register Application Services
builder.Services.AddScoped<MenuCategoryService>();
builder.Services.AddScoped<MenuItemService>();
builder.Services.AddScoped<HeroBannerService>();
builder.Services.AddScoped<AboutUsService>();
builder.Services.AddScoped<AboutFeatureService>();
builder.Services.AddScoped<ReviewService>();

// 6. Build Application
var app = builder.Build();

// 7. Configure HTTP Request Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
