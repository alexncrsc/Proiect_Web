using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using YourNamespace.Models;

var builder = WebApplication.CreateBuilder(args);

// Configure the database context
builder.Services.AddDbContext<ProductDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ProductDBContext")));

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

// Configure authorization
builder.Services.AddAuthorization();

// Configure session
builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".YourApp.Session";
    options.IdleTimeout = TimeSpan.FromMinutes(30);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession(); // Use session middleware here

app.UseAuthentication(); // Use authentication middleware here
app.UseAuthorization(); // Use authorization middleware here

// Configure routing
// Configure routing
app.MapControllerRoute(
    name: "login",
    pattern: "/login",
    defaults: new { controller = "Account", action = "Login" }
);

app.MapControllerRoute(
    name: "categoryProducts",
    pattern: "Products/Category/{categoryName}/{page?}",
    defaults: new { controller = "Products", action = "CategoryProducts" });

app.MapControllerRoute(
    name: "cart",
    pattern: "Cart",
    defaults: new { controller = "Cart", action = "Index" }
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


app.MapControllerRoute(
    name: "casa",
    pattern: "/Casa",
    defaults: new { controller = "Products", action = "Casa" }
);

app.MapControllerRoute(
    name: "auto",
    pattern: "/Auto",
    defaults: new { controller = "Products", action = "Auto" }
);

app.MapControllerRoute(
    name: "haina",
    pattern: "/Haina",
    defaults: new { controller = "Products", action = "Haina" }
);


// Add routes for other categories as needed...


app.Run();
