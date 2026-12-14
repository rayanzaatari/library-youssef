using LibrarySystem.Infrastructure;
using LibrarySystem.Infrastructure.Identity;
using LibrarySystem.Web;

var builder = WebApplication.CreateBuilder(args);

// Localization: every visible word comes from resource files.
builder.Services.AddLocalization(o => o.ResourcesPath = "Resources");

// Register MVC so the application can use Controllers and Views.
builder.Services.AddControllersWithViews()
    .AddViewLocalization()
    .AddDataAnnotationsLocalization(o =>
        o.DataAnnotationLocalizerProvider = (_, factory) =>
            factory.Create(typeof(SharedResource)));

// Register the database and ASP.NET Core Identity services.
builder.Services.AddInfrastructure(builder.Configuration);

// Configure how the application handles authentication.
builder.Services.ConfigureApplicationCookie(options =>
{
    // Send users to the login page when they need to sign in.
    options.LoginPath = "/Account/Login";

    // Send authenticated users to this page if they lack permission.
    options.AccessDeniedPath = "/Account/AccessDenied";
});

var app = builder.Build();

// Create the required Identity roles and initial Admin account.
await IdentitySeeder.SeedAsync(app.Services, app.Configuration);

// Configure error handling and security for production.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Home/NotFound");

// Supported languages: English, Arabic, French.
string[] cultures = ["en-US", "ar-LB", "fr-FR"];
app.UseRequestLocalization(new RequestLocalizationOptions()
    .SetDefaultCulture(cultures[0])
    .AddSupportedCultures(cultures)
    .AddSupportedUICultures(cultures));

app.UseHttpsRedirection();
app.UseRouting();

// Authentication identifies the current user.
// Authorization checks whether that user has permission to access a resource.
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
