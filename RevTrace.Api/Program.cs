using Microsoft.EntityFrameworkCore;
using RevTrace.Api.Data;
using RevTrace.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                    ?? throw new InvalidOperationException("Cors:AllowedOrigins must be configured.");
builder.Services.AddCors(options => options.AddPolicy("Client", policy =>
    policy.WithOrigins(allowedOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod()));

builder.Services.AddDbContext<TraceContext>(options => options.UseNpgsql(
        builder.Configuration.GetConnectionString("TraceContext"),
        ntsOptions => ntsOptions.UseNetTopologySuite()
    )
);

builder.Services.AddScoped<TripService>();
builder.Services.AddScoped<VehicleService>();
builder.Services.AddScoped<TripDataframeService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<TraceContext>();
    var canConnect = await context.Database.CanConnectAsync();
    Console.WriteLine($"{canConnect}");
    await context.Database.MigrateAsync();
    DbInitializer.Initialize(context);
}
app.UseHttpsRedirection();

app.UseCors("Client");

app.UseAuthorization();

app.MapControllers();

app.Run();