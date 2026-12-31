using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RetailPOS.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddIdentity<IdentityUser,IdentityRole>()
.AddEntityFrameworkStores<AuthDbContext>()
.AddDefaultTokenProviders();


// Business database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("RetailPOSConnection")
    ));

// Authentication database
builder.Services.AddDbContext<AuthDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("RetailPOSAuthConnection")
    ));

var app = builder.Build();

// Temporary endpoint to test both database connections.
app.MapGet("/db-check", async (
    ApplicationDbContext db,
    AuthDbContext authDb) =>
{
    try
    {
        bool businessConnected = await db.Database.CanConnectAsync();
        bool authConnected = await authDb.Database.CanConnectAsync();

        return Results.Ok(new
        {
            BusinessDatabase = businessConnected
                ? "Connected"
                : "Not connected",
            AuthenticationDatabase = authConnected
                ? "Connected"
                : "Not connected"
        });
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
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
