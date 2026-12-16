using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NorthgateTeamNotes.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

var demoAdmin = Environment.GetEnvironmentVariable("NORTHGATE_DEMO_ADMIN");
if (!string.IsNullOrWhiteSpace(demoAdmin))
{
    using var scope = app.Services.CreateScope();
    var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var user = await users.FindByEmailAsync(demoAdmin.Trim());
    if (user is null) throw new InvalidOperationException("Register that demo account first.");
    const string role = "Administrator";
    if (!await roles.RoleExistsAsync(role))
    {
        var created = await roles.CreateAsync(new IdentityRole(role));
        if (!created.Succeeded) throw new InvalidOperationException("Could not create the role.");
    }
    if (!await users.IsInRoleAsync(user, role))
    {
        var assigned = await users.AddToRoleAsync(user, role);
        if (!assigned.Succeeded) throw new InvalidOperationException("Could not assign the role.");
    }
    Console.WriteLine("Demo administrator is ready.");
    return;
}

app.Run();

