using Microsoft.EntityFrameworkCore;
using MVC_Northwind_View.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

// Create a new web application builder with command line arguments
var builder = WebApplication.CreateBuilder(args);

#region Database Configuration
// Configure Entity Framework Core with SQL Server
// The connection string is retrieved from appsettings.json
builder.Services.AddDbContext<NorthwindContext>(options => 
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
#endregion

// Add MVC services to the dependency injection container
// This enables controllers and views functionality
builder.Services.AddControllersWithViews();

// Build the web application
var app = builder.Build();

#region HTTP Request Pipeline Configuration
// Configure the HTTP request pipeline based on environment
if (!app.Environment.IsDevelopment())
{
    // In production, use custom error handling
    app.UseExceptionHandler("/Home/Error");
    // Enable HTTP Strict Transport Security (HSTS) for production
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Redirect HTTP requests to HTTPS
app.UseHttpsRedirection();

// Enable serving static files (CSS, JS, images) from wwwroot folder
app.UseStaticFiles();

// Enable routing to determine which controller and action to execute
app.UseRouting();

// Enable authorization middleware (currently not configured with specific policies)
app.UseAuthorization();
#endregion

#region Route Configuration
// Configure the default route pattern
// Default controller is Categories, default action is Index
// Optional id parameter for specific record operations
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Categories}/{action=Index}/{id?}");
#endregion

// Start the web application and begin listening for requests
app.Run();
