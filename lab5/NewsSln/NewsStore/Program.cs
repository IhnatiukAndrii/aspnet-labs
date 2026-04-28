using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using NewsStore.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<NewsDbContext>(opts => {
	opts.UseSqlite(builder.Configuration["ConnectionStrings:NewsConnection"]);
});

builder.Services.AddDbContext<AppIdentityDbContext>(opts => {
    opts.UseSqlite(builder.Configuration["ConnectionStrings:IdentityConnection"]);
});

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options => {
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
})
.AddEntityFrameworkStores<AppIdentityDbContext>();

builder.Services.AddScoped<INewsRepository, EFNewsRepository>();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

var app = builder.Build();

app.UseStaticFiles();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultControllerRoute();

SeedData.EnsurePopulated(app.Services);
IdentitySeedData.EnsurePopulated(app.Services).Wait();

app.Run();
