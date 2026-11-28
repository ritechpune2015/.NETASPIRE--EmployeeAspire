var builder = WebApplication.CreateBuilder(args);
// Add shared Aspire configurations
builder.AddServiceDefaults();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddControllers();
var app = builder.Build();
// Map health endpoints
app.MapDefaultEndpoints();
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();
