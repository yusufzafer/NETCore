using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using StoreApp.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<RepositoryContext>(options =>
    {
        options.UseSqlite(builder.Configuration.GetConnectionString("SqlConnection"));
    }
);

var app = builder.Build();

app.UseHttpsRedirection();
app.UseRouting();

app.MapControllerRoute(
    name:"default",
    pattern:"{controller=home}/{action=Index}/{id?}");

app.Run();
