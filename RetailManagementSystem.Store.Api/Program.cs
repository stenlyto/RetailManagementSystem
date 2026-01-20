using RetailManagementSystem.Application.Extensions;
using RetailManagementSystem.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
	c.SwaggerDoc("v1", new()
	{
		Title = $"Store API - {builder.Configuration["Store:Name"] ?? "Unknown Store"}",
		Version = "v1",
		Description = "Retail Management System - Store Application API (Kafka-based sync)"
	});
});

// Configure Application and Infrastructure layers
builder.Services
	.ConfigureStoreApplication()
	.ConfigureStoreInfrastructure();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI(c =>
	{
		c.SwaggerEndpoint("/swagger/v1/swagger.json", "Store API v1");
	});
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Apply migrations
await app.ApplyStoreMigrationsAsync();

app.Run();
