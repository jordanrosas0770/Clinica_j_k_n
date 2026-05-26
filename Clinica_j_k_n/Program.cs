
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure MySQL DbContext using connection string from appsettings
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
// If connection string is empty or still contains the placeholder, use InMemory for development
if (!string.IsNullOrEmpty(connectionString) && !connectionString.Contains("YOUR_PASSWORD", StringComparison.OrdinalIgnoreCase))
{
    // Use a fixed server version to avoid provider attempting to connect during design-time
    var serverVersion = new MySqlServerVersion(new Version(8, 0, 33));
    builder.Services.AddDbContext<Clinica_j_k_n.Data.ClinicaContext>(options =>
        options.UseMySql(connectionString, serverVersion));
}
else
{
    // If no MySQL configured, use InMemory provider for development and quick testing
    builder.Services.AddDbContext<Clinica_j_k_n.Data.ClinicaContext>(options =>
        options.UseInMemoryDatabase("ClinicaInMemory"));
}

var app = builder.Build();

// Seed InMemory DB with sample data when using InMemory provider
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<Clinica_j_k_n.Data.ClinicaContext>();
        if (context.Database.IsInMemory())
        {
            if (!context.Pacientes.Any())
            {
                context.Pacientes.AddRange(
                    new Clinica_j_k_n.Models.Paciente { NombreCompleto = "Juan Pérez", Identificacion = "12.345.678-9", Edad = 30, Telefono = "+56912345678", Direccion = "Calle Falsa 123", CorreoElectronico = "juan@example.com", Diagnostico = "Consulta general" },
                    new Clinica_j_k_n.Models.Paciente { NombreCompleto = "María López", Identificacion = "11.222.333-4", Edad = 25, Telefono = "+56987654321", Direccion = "Avenida Siempre Viva 742", CorreoElectronico = "maria@example.com", Diagnostico = "Control" }
                );
                context.SaveChanges();
            }
        }
    }
    catch
    {
        // ignore seeding errors in development
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Map route for pacientes controller
app.MapControllerRoute(
    name: "pacientes",
    pattern: "Pacientes/{action=Index}/{id?}",
    defaults: new { controller = "Pacientes", action = "Index" });

// Map attribute-routed controllers as well
app.MapControllers();


app.Run();
