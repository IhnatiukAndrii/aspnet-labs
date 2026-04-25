using Microsoft.EntityFrameworkCore;
using NewsStore.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<NewsDbContext>(opts => {
	opts.UseSqlite(builder.Configuration["ConnectionStrings:NewsConnection"]);
});

builder.Services.AddScoped<INewsRepository, EFNewsRepository>();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

var app = builder.Build();

app.UseStaticFiles();
app.UseSession();

app.MapDefaultControllerRoute();

SeedData.EnsurePopulated(app);

app.Run();
