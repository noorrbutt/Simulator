using System.Globalization;
using QueuingModelSimulator.Services;
using QueuingModelSimulator.Services.QueueModels;

// Use dot (.) for decimals everywhere so the JavaScript graphs never break
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);

// MVC = Controllers + Views
builder.Services.AddControllersWithViews();

// Backend services
builder.Services.AddSingleton<DataService>();
builder.Services.AddSingleton<QueueCatalog>();
builder.Services.AddSingleton<QueueSimulator>();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

// URL pattern: /Queue/Model/mm1   or   /Queue/Simulator/ggs
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
