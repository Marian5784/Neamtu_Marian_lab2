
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

// Configurarea Identity
builder.Services
    .AddDefaultIdentity<ApplicationUser>(options =>
        options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<LibraryIdentityContext>();

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Servicii pentru Razor Pages
builder.Services.AddRazorPages();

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
