using Microsoft.EntityFrameworkCore;
using ProductManagementApi.Data;
using System.Runtime.CompilerServices;
using ProductManagementApi.Models;
using ProductManagementApi.Data.Entitity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ProductDbContext>(options => { 
        options.UseInMemoryDatabase("ProductDB"); 
        options.EnableSensitiveDataLogging(); });

//CORS - allow cross origin request. For demo purpose allow any origin. In production restrict origin.
builder.Services.AddCors(options => 
    options.AddPolicy("AllowFrontEnd", policy => 
        policy.AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod()));

//Configure Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

//Configure AutoMapper
builder.Services.AddAutoMapper(cfg => {
    cfg.CreateMap<Product, ProductModel>(); 
    cfg.CreateMap<ProductModel, Product>(); });

// Add services to the container.
builder.Services.AddScoped<IProductRepository, ProductRepository>();

builder.Services.AddControllers();

// add swagger
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger(); ;
    app.UseSwaggerUI();    
}

app.UseCors("AllowFrontEnd");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

//seed Product data
using (var scope = app.Services.CreateScope())
{ 
    var dbContext = scope.ServiceProvider.GetRequiredService<ProductDbContext>();

    if (!dbContext.Products.Any())
    {
        dbContext.Products.AddRange(new Product { Price = 100, ProductName = "TootPaste" },
            new Product { Price = 50, ProductName = "Floss" },
            new Product { Price = 500, ProductName = "Face Cream" });
        dbContext.SaveChanges();
    }
}

app.Run();
