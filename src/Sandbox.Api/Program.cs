using FluentValidation;
using Sandbox.Api.Products;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<IProductService, ProductService>();
builder.Services.AddTransient<IValidator<ProductRequest>, ProductRequestValidator>();

var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapControllers();
app.MapOpenApi();
app.MapScalarApiReference();
app.Run();
