using ChatAppApi.Interfaces;
using ChatAppApi.Services;
using ChatAppApi.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Register the service
builder.Services.AddScoped<IUserService, UserService>();

// Add Controllers
builder.Services.AddControllers();

builder.Services.AddSignalR();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .AllowAnyOrigin(); // for testing only
    });
});

var app = builder.Build();

app.UseCors();

// Enable routing for controllers
app.MapControllers();

app.MapHub<ChatHub>("/chathub");

app.UseDefaultFiles();
app.UseStaticFiles();

app.Run();
