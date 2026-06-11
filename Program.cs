using CouponApi.Data;
using CouponApi.Middleware;
using CouponApi.Repositories;
using CouponApi.Repositories.Interfaces;
using CouponApi.Services;
using CouponApi.Services.Interfaces;
using CouponApi.UnitOfWork;
using CouponApi.UnitOfWork.Interfaces;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


// Controllers

builder.Services.AddControllers();


// Swagger

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// DbContext

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});


// Repository

builder.Services.AddScoped<ICouponRepository, CouponRepository>();


// Unit Of Work

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();


// Services

builder.Services.AddScoped<ICouponService, CouponService>();


// FluentValidation

builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddValidatorsFromAssemblyContaining<Program>();


var app = builder.Build();


// Seed Data

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    await SeedData.InitializeAsync(dbContext);
}


// Middleware

app.UseMiddleware<GlobalExceptionMiddleware>();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

app.MapControllers();

app.Run();