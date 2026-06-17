using CarParkApi.ConfigurationDataProvider;
using CarParkApi.Data;
using CarParkApi.Services.ParkingService;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("CarParkDb"));

builder.Services.AddSingleton<IConfigurationDataProvider,ConfigurationDataProvider>();
builder.Services.AddScoped<IParkingService, ParkingService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
	var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
	var configuration = scope.ServiceProvider.GetRequiredService<IConfigurationDataProvider>();

	DatabaseSeeder.Seed(db, configuration);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler(exceptionApp =>
{
	exceptionApp.Run(async context =>
	{
		context.Response.StatusCode = 500;

		await context.Response.WriteAsJsonAsync(new
		{
			Error = "Unexpected error."
		});
	});
});


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
