using GymCalculator.BLL.Services;

var builder = WebApplication.CreateBuilder(args);

// Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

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

// Basic request logging
app.Use(async (context, next) =>
{
    var requestLogger = context.RequestServices.GetRequiredService<ILogger<Program>>();

    requestLogger.LogInformation(
        "Request started: {Method} {Path}",
        context.Request.Method,
        context.Request.Path);

    await next();

    requestLogger.LogInformation(
        "Request completed: {Method} {Path} responded {StatusCode}",
        context.Request.Method,
        context.Request.Path,
        context.Response.StatusCode);
});

// MVC default route (adjust if your controller/action differ)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=LiftStats}/{action=Create}/{id?}");

// IMPORTANT: keeps the process running and starts Kestrel
app.Run();
