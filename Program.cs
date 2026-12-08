
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Neamtu_Marian_lab2.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration
    .GetConnectionString("Neamtu_Marian_lab2Context")
    ?? throw new InvalidOperationException(
        "Connection string 'Neamtu_Marian_lab2Context' not found.");

// Contextul principal al bibliotecii
builder.Services.AddDbContext<Neamtu_Marian_lab2Context>(options =>
    options.UseSqlServer(connectionString));

// Contextul pentru autentificare (Identity)
builder.Services.AddDbContext<LibraryIdentityContext>(options =>
    options.UseSqlServer(connectionString));

// Configurarea Identity si a rolurilor
builder.Services
    .AddDefaultIdentity<ApplicationUser>(options =>
        options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<LibraryIdentityContext>();

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Politica de autorizare pentru administratori
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminPolicy", policy =>
        policy.RequireRole("Admin"));
});

// Servicii pentru Razor Pages
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Books");
    options.Conventions.AllowAnonymousToPage("/Books/Index");
    options.Conventions.AllowAnonymousToPage("/Books/Details");

    options.Conventions.AuthorizeFolder("/Members", "AdminPolicy");
    options.Conventions.AuthorizeFolder("/Publishers", "AdminPolicy");
    options.Conventions.AuthorizeFolder("/Categories", "AdminPolicy");
});

var app = builder.Build();

// Configurarea aplicatiei
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

// Autentificare si autorizare
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
