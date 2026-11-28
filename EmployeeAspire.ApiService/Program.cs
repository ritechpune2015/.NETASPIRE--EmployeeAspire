using EmployeeAspire.ApiService.HeathChecks;
using EmployeeAspire.ApiService.Telemetry;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient("DepartmentApi");

builder.Services
    .AddHealthChecks()
    .AddCheck<DepartmentApiHealthCheck>(
        "department-api");


// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

builder.Services.AddSingleton<EmployeeMetrics>();

// Add services to the container.
builder.Services.AddProblemDetails();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapDefaultEndpoints();

app.MapControllers();

app.Run();

