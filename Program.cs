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

// Seed the first Admin user
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var configuration = services.GetRequiredService<IConfiguration>();

    var userName = configuration["AdminSeed:UserName"];
    var email = configuration["AdminSeed:Email"];
    var password = configuration["AdminSeed:Password"];

    if (string.IsNullOrWhiteSpace(userName) ||
        string.IsNullOrWhiteSpace(email) ||
        string.IsNullOrWhiteSpace(password))
    {
        throw new Exception("Admin seed credentials are missing.");
    }

    var adminRoleExists = await roleManager.RoleExistsAsync("Admin");

    if (!adminRoleExists)
    {
        throw new Exception("Admin role does not exist. Apply the AuthDbContext migration first.");
    }

    var admin = await userManager.FindByNameAsync(userName);

    if (admin == null)
    {
        admin = new IdentityUser
        {
            UserName = userName,
            Email = email,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(admin, password);

        if (!result.Succeeded)
        {
            throw new Exception(
                string.Join(", ", result.Errors.Select(e => e.Description))
            );
        }
    }

    if (!await userManager.IsInRoleAsync(admin, "Admin"))
    {
        var result = await userManager.AddToRoleAsync(admin, "Admin");

        if (!result.Succeeded)
        {
            throw new Exception(
                string.Join(", ", result.Errors.Select(e => e.Description))
            );
        }
    }
}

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
