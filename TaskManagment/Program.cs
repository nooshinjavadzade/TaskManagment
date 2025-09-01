using FluentValidation;
using FluentValidation.AspNetCore;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using TaskManagment.Data;
using TaskManagment.FluentValidation;
using TaskManagment.Middlewares;
using TaskManagment.Repositories;
using TaskManagment.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ---------- DbContext ----------
builder.Services.AddDbContext<CommandDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton<QueryDbContext>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("MongoConnection");
    var databaseName = configuration["MongoDatabaseName"];
    return new QueryDbContext(connectionString, databaseName);
});

// ---------- Mapster Mapper ----------
var config = TypeAdapterConfig.GlobalSettings;
config.Scan(typeof(Program).Assembly); 
builder.Services.AddSingleton(config);
builder.Services.AddScoped<IMapper, ServiceMapper>();

// ---------- Dependency Injection ----------
// Repositories
builder.Services.AddScoped<ITaskRepositoryQuery, TaskRepositoryQuery>();
builder.Services.AddScoped<IUserRepositoryQuery, UserRepositoryQuery>();
builder.Services.AddScoped<ITaskRepositoryQuery, TaskRepositoryQuery>();
builder.Services.AddScoped<IUserRepositoryQuery, UserRepositoryQuery>();

// Services
builder.Services.AddScoped<ITaskServiceQuery, TaskServiceQuery>();
builder.Services.AddScoped<IUserServiceQuery, UserServiceQuery>();
builder.Services.AddScoped<IUserServiceCommand, UserServiceCommand>();
builder.Services.AddScoped<ITaskServiceCommand, TaskServiceCommand>();

// ---------- FluentValidation ----------
builder.Services.AddValidatorsFromAssemblyContaining<CreateTaskDtoValidator>();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();

// ---------- Build App ----------
var app = builder.Build();

// ---------- Middleware ----------
app.UseMiddleware<ErrorHandeling>();
builder.Logging.AddConsole();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
