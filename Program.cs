using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RetailPOS.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options=>
options.UseSqlServer(
    builder.Configuration.GetConnectionString("DefaultConnection")
));

builder.Services.AddDbContext<AuthDbContext>(options=>
options.UseSqlServer(
    builder.Configuration.GetConnectionString("DefaultConnection")
));



var app = builder.Build();

app.MapGet("/db-check", async (ApplicationDbContext db) =>
{
    try
    {
        bool connected = await db.Database.CanConnectAsync();

        if (connected)
        {
            return Results.Ok("Database connected successfully!");
        }

        return Results.Problem("Unable to connect to database.");
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
