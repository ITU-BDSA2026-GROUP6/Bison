using Bison.Domain.Models;
using System;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
// The database file is set by BISONDBPATH. Without it, the file is placed in the temp folder.
var dbPath = Environment.GetEnvironmentVariable("BISONDBPATH")
             ?? Path.Combine(Path.GetTempPath(), "bison.db");
builder.Services.AddDbContext<BisonDbContext>(options => options.UseSqlite($"Data Source={dbPath}"));
builder.Services.AddScoped<IPostRepository, PostRepository>();
builder.Services.AddScoped<IObservationService, ObservationService>();

//Password requirements
builder.Services.AddDefaultIdentity<Author>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedAccount = true;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireDigit = false;
    options.Password.RequireNonAlphanumeric = false;
}).AddRoles<IdentityRole>()
.AddEntityFrameworkStores<BisonDbContext>();

// GitHub login is only enabled when configured, since the app fails on every request otherwise.
var gitHubClientId = builder.Configuration["Authentication:GitHub:ClientId"];
var gitHubClientSecret = builder.Configuration["Authentication:GitHub:ClientSecret"];
if (!string.IsNullOrEmpty(gitHubClientId) && !string.IsNullOrEmpty(gitHubClientSecret))
{
    builder.Services.AddAuthentication()
        .AddGitHub(options =>
        {
            options.ClientId = gitHubClientId;
            options.ClientSecret = gitHubClientSecret;
        });
}

var app = builder.Build();

// Create/update the database from the migrations
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BisonDbContext>();
    context.Database.Migrate();
    DbInitializer.SeedDatabase(context);

    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Author>>();

    await SeedUserAsync(userManager, "edka@itu.dk","123456");
    await SeedUserAsync(userManager, "debloh@itu.dk","password");
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.MapGet("/", () => Results.Redirect("/obs")); //Redirects to the observations instead of getting 404. 
app.Run();


// Creates a user with a confirmed email, unless a user with that email exists.
static async Task SeedUserAsync(
    UserManager<Author> userManager, string email, string? password)
{
    if (await userManager.FindByEmailAsync(email) is not null) return;

    if (string.IsNullOrWhiteSpace(password))throw new InvalidOperationException($"Missing seed password for {email}.");

    var result = await userManager.CreateAsync
    (
        new Author
    {
        UserName = email,
        Email = email,
        EmailConfirmed = true
    }, 
        password
    );

    if (!result.Succeeded) throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
}
// Makes Program visible to the integration tests.
public partial class Program { }