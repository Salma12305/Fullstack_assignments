var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSingleton<assignment_2.Repository.IProductRepository, assignment_2.Repository.ProductRepository>();
builder.Services.AddSingleton<assignment_2.Services.IProductService, assignment_2.Services.ProductService>();

var app = builder.Build();
app.UseMiddleware<assignment_2.Middleware.GlobalExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
