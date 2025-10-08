using AppTrack.CORE.DataAccess;
using AppTrack.CORE.Repositories;
using AppTrack.CORE.Services;
using AppTrack.DOMAIN;
using Microsoft.EntityFrameworkCore;
using System;

SQLitePCL.Batteries_V2.Init();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<AppTrackDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("AppTrack")));

builder.Services.AddScoped<IAppRepository, AppRepository>();
builder.Services.AddScoped<IAppService, AppService>();

var app = builder.Build();

using var scope = app.Services.CreateScope();
var db = scope.ServiceProvider.GetRequiredService<AppTrackDbContext>();
db.Database.Migrate();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
