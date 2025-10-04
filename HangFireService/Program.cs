using Hangfire;
using Hangfire.SqlServer;
using HangFireService;
using Microsoft.AspNetCore.Builder;

var builder = WebApplication.CreateBuilder(args);

// Hangfire setup
builder.Services.AddHangfire(config =>
    config.UseSqlServerStorage(
        builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHangfireServer();

// Register services
builder.Services.AddTransient<JobService>();

builder.Services.AddHostedService<Worker>();


var app = builder.Build();

// ✅ Hangfire Dashboard
app.UseHangfireDashboard("/hangfire");

// Default test endpoint
app.MapGet("/", () => "Hangfire Worker + Dashboard Running!");

app.Run();
