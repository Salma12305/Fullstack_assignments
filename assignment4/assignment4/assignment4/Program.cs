using Asp.Versioning;
using assignment4.Repositories;
using assignment4.Services;
using assignment4.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddOpenApi();
builder.Services.AddSingleton<assignment4.Services.ITaskv1Services, assignment4.Services.Taskv1Services>();
builder.Services.AddSingleton<assignment4.Services.ITaskv2Services, assignment4.Services.Taskv2Services>();
builder.Services.AddSingleton<assignment4.Repositories.ITaskv1Repo, assignment4.Repositories.Taskv1Repo>();
builder.Services.AddSingleton<assignment4.Repositories.ITaskv2Repo, assignment4.Repositories.Taskv2Repo>();


builder.Services.AddApiVersioning(options =>
    {
        options.DefaultApiVersion = new ApiVersion(1, 0);
        options.AssumeDefaultVersionWhenUnspecified = true;
        options.ReportApiVersions = true;
    }).AddApiExplorer(options =>
    {
        options.GroupNameFormat = "'v'VVV";
        options.SubstituteApiVersionInUrl = true;
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseMiddleware<Sunset>();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
