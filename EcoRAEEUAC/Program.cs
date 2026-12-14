using EcoRAEEUAC.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// La cadena de conexión llega por variable de entorno desde docker-compose:
//   ConnectionStrings__Default=Server=mysql-raee;Port=3306;...
var cs = builder.Configuration.GetConnectionString("Default")
         ?? "Server=localhost;Port=3306;Database=ecoraee_db;User=root;Password=raee123";

builder.Services.AddDbContext<AppDbContext>(o => o.UseMySql(cs, new MySqlServerVersion(new Version(8, 0, 0))));
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Crea el esquema y siembra datos de ejemplo, reintentando hasta que MySQL esté listo.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var log = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    for (var intento = 1; intento <= 30; intento++)
    {
        try
        {
            DbInicializador.Inicializar(db);
            DbInicializador.Sembrar(db);
            log.LogInformation("Conexión con MySQL establecida (intento {n}).", intento);
            break;
        }
        catch (Exception ex) when (intento < 30)
        {
            log.LogWarning("MySQL aún no disponible (intento {n}): {m}", intento, ex.Message);
            Thread.Sleep(2000);
        }
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
