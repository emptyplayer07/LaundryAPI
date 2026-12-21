
using LaundryApi.Data;
using LaundryApi.Interface;
using LaundryApi.Services;
using Microsoft.EntityFrameworkCore;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// PostgreSQL Database (Neon)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

var npgsqlBuilder = new NpgsqlConnectionStringBuilder(connectionString)
{
    SearchPath = "poslaundry,public"
};

Console.WriteLine($"PostgreSQL Search Path configured: {npgsqlBuilder.SearchPath}");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(npgsqlBuilder.ConnectionString)
);

// Dependency Injection
builder.Services.AddScoped<IAppUserService, AppUserService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IMembershipService, MembershipService>();

// CORS Configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("LaundryFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware
app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("LaundryFrontend");

app.UseAuthorization();

// Map Controllers
app.MapControllers();

app.Run();
