using GymRanker.BLL.Services;
using GymRanker.DAL.Data;
using GymRanker.DAL.Repositories;
using GymRanker.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"), x => x.MigrationsAssembly("GymRanker.DAL")));
builder.Services.AddScoped<ILiftStatsRepository, LiftStatsRepository>();
builder.Services.AddScoped<LiftAnalysisService>();
builder.Services.AddSingleton<PrecomputedStats>(sp =>
{
    // create a scope just to resolve AppDbContext
    using var scope = sp.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    return new PrecomputedStats(db);
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapDefaultControllerRoute();

app.Run();
