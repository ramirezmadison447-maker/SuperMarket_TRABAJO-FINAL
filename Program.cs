using SuperMarket.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using SuperMarket.Models;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Here I'm Building the SQL DataBase and calling my server connection (att: Madison)
builder.Services.AddDbContext<SuperMarketContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, s =>
       {
           s.LoginPath = "/Cuenta/Login";
           s.AccessDeniedPath = "/Cuenta/AccesoDenegado";
    
       });

var app = builder.Build();

// Adding my default admin.
using var scope = app.Services.CreateScope();

var db = scope.ServiceProvider.GetRequiredService<SuperMarketContext>();

var hasher = new PasswordHasher<Usuarios>();

if (!db.Usuario.Any())
{
    var passwordInicial = builder.Configuration["Clave"] ?? throw new Exception("Coloca la contrasena correcta");
    var adminUser = new Usuarios { NombreUsuario = "Madison", Rol = "Admin" };
    adminUser.PasswordHash = hasher.HashPassword(adminUser, passwordInicial);
    db.Usuario.Add(adminUser);
    db.SaveChanges();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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


