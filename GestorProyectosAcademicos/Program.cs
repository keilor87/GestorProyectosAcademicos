using Microsoft.EntityFrameworkCore;
using GestorProyectoAcademico.Data; // IMPORTANTE: Esto conecta con tu carpeta Data

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// ---------------------------------------------------------
// 1. CONFIGURACIÓN DE LA BASE DE DATOS
// ---------------------------------------------------------
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ---------------------------------------------------------
// 2. CONFIGURACIÓN DE LA AUTENTICACIÓN (LOGIN)
// ---------------------------------------------------------
builder.Services.AddAuthentication("CookieAuth")
    .AddCookie("CookieAuth", config =>
    {
        config.Cookie.Name = "Gestor.Cookie"; // El nombre de tu cookie de sesión
        config.LoginPath = "/Acceso/Login";   // Si no ha iniciado sesión, enviarlo aquí
        config.AccessDeniedPath = "/Acceso/Login"; // Si no tiene permiso, enviarlo aquí
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ---------------------------------------------------------
// 3. ACTIVAR LOS MIDDLEWARES DE SEGURIDAD
// (El orden aquí es CRÍTICO: Primero Authentication, luego Authorization)
// ---------------------------------------------------------
app.UseAuthentication(); // ¿Quién es el usuario?
app.UseAuthorization();  // ¿Tiene permiso el usuario?

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Acceso}/{action=Login}/{id?}");
// He cambiado Home por Acceso/Login para que sea la primera pantalla al abrir

app.Run();