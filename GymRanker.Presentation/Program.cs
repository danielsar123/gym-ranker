using GymCalculator.BLL.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// Precomputed config
var pre = builder.Configuration.GetSection("Precomputed");
var baseDir = pre["BaseDir"] ?? Path.Combine(builder.Environment.ContentRootPath, "wwwroot", "precomputed");
var filePattern = pre["FilePattern"] ?? "precomputed_{ageClass}.json";

// DI
builder.Services.AddSingleton(new PrecomputedStats(baseDir, filePattern));
// If you use a service layer:
builder.Services.AddScoped<LiftAnalysisService>();

var app = builder.Build();

// Error handling
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// MVC default route (adjust if your controller/action differ)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=LiftStats}/{action=Create}/{id?}");

// IMPORTANT: keeps the process running and starts Kestrel
app.Run();
