using System.Globalization;
using RentalCarApp;

// use English number and date format (the computer is Turkish, 12,50 vs 12.50 problem)
var culture = new CultureInfo("en-US");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// we keep the logged in user in the session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
});

// QuestPDF needs this line (free community license)
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

var app = builder.Build();

// read the connection strings from appsettings.json
Db.ConnectionString = builder.Configuration.GetConnectionString("RentalCarDB");
Db.MasterConnectionString = builder.Configuration.GetConnectionString("Master");

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
