using Biblioteca.BusinessLogic.Services;
using Biblioteca.DataAccess;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Cadena de conexión definida en appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "No se encontró la cadena de conexión 'DefaultConnection' en appsettings.json");

// Una sola línea registra la Capa de Negocio y, en cascada, la Capa de Datos.
builder.Services.AddServiceConnector(connectionString);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Crea la base de datos y las tablas si aun no existen.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (context.Database.GetMigrations().Any())
    {
        // Si el proyecto tiene migraciones (Add-Migration), se aplican.
        context.Database.Migrate();
    }
    else
    {
        // Si no hay migraciones, se crea el esquema directamente desde el modelo.
        context.Database.EnsureCreated();
    }
}

app.Run();
