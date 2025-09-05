using Mapster;
using MedicalAppointmentSystem.Backend.Errors;
using MedicalAppointmentSystem.Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddDbContext<DatabaseContext>(
    options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddMapster();

builder.Services.AddProblemDetails(
    options =>
    {
        options.CustomizeProblemDetails = context =>
        {
            context.ProblemDetails.Instance = $"{context.HttpContext.Request.Method}: {context.HttpContext.Request.Path}";
            context.ProblemDetails.Extensions.TryAdd("traceId", context.HttpContext.TraceIdentifier);
        };
    }
);

builder.Services.AddExceptionHandler<ExceptionHandler>();

builder.Services.AddCors(
    options => options.AddDefaultPolicy(
        builder =>
        {
            builder.AllowAnyOrigin();
            builder.AllowAnyMethod();
            builder.AllowAnyHeader();
        })
);

var app = builder.Build();

// Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
// {
app.MapOpenApi();
app.MapScalarApiReference();
// }

app.UseStatusCodePages();


app.UseHttpsRedirection();

app.UseCors();

app.UseAuthorization();

app.MapControllers();

DatabaseSeeder.SeedDatabase(app.Services.CreateScope().ServiceProvider.GetRequiredService<DatabaseContext>());


app.Run();
