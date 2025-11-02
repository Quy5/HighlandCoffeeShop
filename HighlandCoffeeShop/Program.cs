using Microsoft.EntityFrameworkCore;
using HighlandCoffeeShop.Data;
using Microsoft.AspNetCore.Identity;
using HighlandCoffeeShop.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();


builder.Services.AddControllersWithViews();
builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    await DbInitializer.SeedRolesAndAdmin(userManager, roleManager);
}


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

// Seed data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate();
    if (!context.Products.Any())
    {
        context.Products.AddRange(
            new Product { Name = "C� Ph� ?en ?�", Description = "C� ph� ?en nguy�n ch�?t pha ?�", Price = 25000, ImageUrl = "/images/cafe-den.jpg", Category = "C� Ph�" },
            new Product { Name = "Tr� Xanh ?�", Description = "Tr� xanh t??i m�t", Price = 30000, ImageUrl = "/images/tra-xanh.jpg", Category = "Tr�" },
            new Product { Name = "B�nh M� Thi?t N???ng", Description = "B�nh m� thi?t n???ng th?m ngon", Price = 35000, ImageUrl = "/images/banh-mi.jpg", Category = "B�nh" }
        );
        context.Stores.AddRange(
            new Store { Name = "Highland Coffee Nguyên", Address = "123 Nguyễn Huệ, Q1, TP.HCM", Latitude = 10.7745, Longitude = 106.7019 },
            new Store { Name = "Highland Coffee Vincom", Address = "456 Lê Lợii, Q1, TP.HCM", Latitude = 10.7725, Longitude = 106.6980 }
        );
        context.SaveChanges();
    }
}

app.Run();