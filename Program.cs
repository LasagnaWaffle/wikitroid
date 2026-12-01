using Microsoft.EntityFrameworkCore;
using Wikitroid.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var connectionString = builder.Configuration.GetConnectionString("Wikitroid")
    ?? throw new InvalidOperationException("Connection string 'Wikitroid' is missing from appsettings.json.");

// An explicit server version avoids opening a connection at startup; leave it blank to auto-detect.
var configuredVersion = builder.Configuration["Database:ServerVersion"];
var serverVersion = string.IsNullOrWhiteSpace(configuredVersion)
    ? ServerVersion.AutoDetect(connectionString)
    : ServerVersion.Parse(configuredVersion);

builder.Services.AddDbContext<WikitroidContext>(options =>
    options.UseMySql(connectionString, serverVersion));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapRazorPages();

app.Run();
