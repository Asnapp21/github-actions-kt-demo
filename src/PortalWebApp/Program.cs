var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseStaticFiles();
app.MapGet("/", () => "PortalWebApp v2.1.0 is running on IIS!");
app.MapGet("/api/health", () => new { status = "Healthy", version = "2.1.0" });

app.Run();
