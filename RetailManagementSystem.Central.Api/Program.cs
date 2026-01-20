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
		Title = "Central API - Retail Management System",
		Version = "v1",
		Description = "Central headquarters application for the Retail Management System (Kafka-based sync)"
	});
});

// Configure Application and Infrastructure layers
builder.Services
	.ConfigureCentralApplication()
	.ConfigureCentralInfrastructure();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI(c =>
	{
		c.SwaggerEndpoint("/swagger/v1/swagger.json", "Central API v1");
	});
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Apply migrations and seed demo stores
await app.ApplyCentralMigrationsAndSeedAsync();

app.Run();
