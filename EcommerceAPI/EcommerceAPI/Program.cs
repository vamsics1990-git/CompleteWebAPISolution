using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using EcommerceAPI.Repositories;
using EcommerceAPI.Services;
using EcommerceAPI.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Mvc;
using EcommerceAPI.Hubs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSignalR();


// 1. Register the Database (AppDbContext)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=Ecommerce.db"));

// DEPENDENCY INJECTION REGISTRATION:
builder.Services.AddScoped<IProductRepository, ProductRepository>();

// 2. Register the Service (ProductService)
builder.Services.AddScoped<ProductService>();

builder.Services.AddEndpointsApiExplorer();


builder.Services.AddSwaggerGen(options =>   
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter 'Bearer' followed by space and JWT token"
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});
builder.Services.AddAutoMapper(typeof(Program));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey =
            new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("ThisIsMyVeryVerySecureSecretKeyForJwtAuthentication12345"))
    };
});

    // Add CORS
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowBlazor",
        policy =>
        {
            policy.WithOrigins("https://localhost:7029")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
    }   );

        builder.Services.AddAuthorization();

    builder.Services.AddApiVersioning(options =>
    {
        options.DefaultApiVersion = new ApiVersion(1,0);
        options.AssumeDefaultVersionWhenUnspecified = true;
        options.ReportApiVersions = true;
    });

        var app = builder.Build();

        app.UseHttpsRedirection();

        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseCors("AllowBlazor"); // Enable CORS

        app.MapGet("/", () => Results.Redirect("/swagger"));
   

        // app.UseAuthentication();
        // app.UseAuthorization();

        app.MapControllers();
        app.MapHub<ProductHub>("/producthub");

        app.Run();

