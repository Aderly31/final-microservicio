using EcoRAEEUAC.Models;
using Microsoft.AspNetCore.Identity;

namespace EcoRAEEUAC.Data
{
    // Crea el esquema (si no existe) y siembra datos de ejemplo, sin perder datos ya registrados.
    public static class DbInicializador
    {
        public const string RolAdministrador = "Administrador";
        public const string RolUsuario = "Usuario";

        public static void Inicializar(AppDbContext db)
        {
            db.Database.EnsureCreated();
        }

        // Crea los roles Administrador/Usuario y dos cuentas de prueba (una por rol), si no existen aún.
        public static async Task SembrarUsuariosAsync(IServiceProvider servicios)
        {
            var roleManager = servicios.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = servicios.GetRequiredService<UserManager<ApplicationUser>>();

            foreach (var rol in new[] { RolAdministrador, RolUsuario })
            {
                if (!await roleManager.RoleExistsAsync(rol))
                    await roleManager.CreateAsync(new IdentityRole(rol));
            }

            await CrearUsuarioSiNoExiste(userManager, "admin@ecoraee.uac", "Admin@2026", "Administrador EcoRAEE", RolAdministrador);
            await CrearUsuarioSiNoExiste(userManager, "usuario@ecoraee.uac", "Usuario@2026", "Usuario EcoRAEE", RolUsuario);
        }

        private static async Task CrearUsuarioSiNoExiste(UserManager<ApplicationUser> userManager, string email, string password, string nombreCompleto, string rol)
        {
            if (await userManager.FindByEmailAsync(email) != null) return;

            var usuario = new ApplicationUser { UserName = email, Email = email, NombreCompleto = nombreCompleto, EmailConfirmed = true };
            var resultado = await userManager.CreateAsync(usuario, password);
            if (resultado.Succeeded)
                await userManager.AddToRoleAsync(usuario, rol);
        }

        public static void Sembrar(AppDbContext db)
        {
            if (db.Campanas.Any()) return; // ya hay datos: no se vuelve a sembrar

            var campanas = new List<CampanaAmbiental>
            {
                new() { Nombre = "Recicla tu RAEE - Ciudad Universitaria", Fecha = DateTime.Today.AddDays(-20), Lugar = "Campus Ciudad Universitaria", Responsable = "Ing. Rocío Salazar", Descripcion = "Jornada de acopio de equipos electrónicos en desuso de estudiantes y docentes." },
                new() { Nombre = "EcoRAEE Escolar", Fecha = DateTime.Today.AddDays(-7), Lugar = "I.E. Túpac Amaru - San Jerónimo", Responsable = "Lic. Henry Ccahuana", Descripcion = "Sensibilización ambiental dirigida a escolares de nivel secundario." },
                new() { Nombre = "Semana Ambiental UAC 2026", Fecha = DateTime.Today, Lugar = "Auditorio Principal UAC", Responsable = "Comisión RSU", Descripcion = "Feria informativa con stands de sensibilización y recolección de RAEE." },
                new() { Nombre = "Campus Limpio - Segunda Jornada", Fecha = DateTime.Today.AddDays(10), Lugar = "Campus Larapa", Responsable = "Ing. Marco Quispe", Descripcion = "Segunda jornada semestral de recolección y difusión del manejo de RAEE." },
            };
            db.Campanas.AddRange(campanas);
            db.SaveChanges();

            var participantes = new List<Participante>
            {
                new() { Nombre = "Ana Lucía Huamán Quispe", Tipo = "Estudiante", Documento = "2021012345", Email = "ana.huaman@uandina.edu.pe", Telefono = "984111222", CampanaId = campanas[0].Id, FechaRegistro = campanas[0].Fecha.AddHours(9) },
                new() { Nombre = "Luis Fernando Mamani Ttito", Tipo = "Estudiante", Documento = "2020098765", Email = "luis.mamani@uandina.edu.pe", Telefono = "984222333", CampanaId = campanas[0].Id, FechaRegistro = campanas[0].Fecha.AddHours(9) },
                new() { Nombre = "Mtro. Luis Alvaro Monzón Condori", Tipo = "Docente", Documento = "40123456", Email = "lmonzon@uandina.edu.pe", Telefono = "984333444", CampanaId = campanas[0].Id, FechaRegistro = campanas[0].Fecha.AddHours(9) },
                new() { Nombre = "Rosa Elvira Ccama Flores", Tipo = "Ciudadano", Documento = "41123456", Telefono = "984444555", CampanaId = campanas[0].Id, FechaRegistro = campanas[0].Fecha.AddHours(10) },
                new() { Nombre = "Jhon Edison Quispe Álvarez", Tipo = "Estudiante", Documento = "2019056789", Email = "jhon.quispe@uandina.edu.pe", CampanaId = campanas[1].Id, FechaRegistro = campanas[1].Fecha.AddHours(9) },
                new() { Nombre = "Lic. Henry Ccahuana Puma", Tipo = "Docente", Documento = "42123456", Telefono = "984555666", CampanaId = campanas[1].Id, FechaRegistro = campanas[1].Fecha.AddHours(9) },
                new() { Nombre = "Estudiantes I.E. Túpac Amaru (grupo)", Tipo = "Ciudadano", Documento = "IE-TA-2026", CampanaId = campanas[1].Id, FechaRegistro = campanas[1].Fecha.AddHours(10) },
                new() { Nombre = "Diego Alonso Cusi Huillca", Tipo = "Estudiante", Documento = "2022034567", Email = "diego.cusi@uandina.edu.pe", Telefono = "983111222", CampanaId = campanas[2].Id, FechaRegistro = campanas[2].Fecha.AddHours(8) },
                new() { Nombre = "Carmen Rosa Ayma Soncco", Tipo = "Estudiante", Documento = "2021076543", Email = "carmen.ayma@uandina.edu.pe", CampanaId = campanas[2].Id, FechaRegistro = campanas[2].Fecha.AddHours(8) },
                new() { Nombre = "Ing. Marco Antonio Quispe Rojas", Tipo = "Docente", Documento = "43123456", Telefono = "983222333", CampanaId = campanas[2].Id, FechaRegistro = campanas[2].Fecha.AddHours(9) },
                new() { Nombre = "Sofía Valeria Mendoza Torres", Tipo = "Ciudadano", Documento = "44123456", CampanaId = campanas[2].Id, FechaRegistro = campanas[2].Fecha.AddHours(9) },
            };
            db.Participantes.AddRange(participantes);

            var materiales = new List<MaterialEducativo>
            {
                new() { Titulo = "¿Qué son los RAEE y por qué importan?", Tipo = "Infografía", Descripcion = "Infografía introductoria sobre los residuos eléctricos y electrónicos.", UrlRecurso = "/uploads/material/infografia-que-son-raee.png", FechaPublicacion = DateTime.Today.AddDays(-25), CampanaId = campanas[0].Id },
                new() { Titulo = "Pasos para desechar correctamente un celular", Tipo = "Infografía", Descripcion = "Guía paso a paso para la disposición segura de celulares en desuso.", UrlRecurso = "/uploads/material/infografia-celulares.png", FechaPublicacion = DateTime.Today.AddDays(-18), CampanaId = campanas[0].Id },
                new() { Titulo = "RAEE: impacto ambiental si no se reciclan", Tipo = "Video", Descripcion = "Video explicativo sobre el impacto ambiental de los RAEE.", UrlRecurso = "https://www.youtube.com/watch?v=EcoRAEE-UAC-demo", FechaPublicacion = DateTime.Today.AddDays(-15), CampanaId = null },
                new() { Titulo = "Reglamento Nacional de Gestión de RAEE (resumen)", Tipo = "Documento PDF", Descripcion = "Resumen del marco normativo peruano sobre RAEE (D.S. N.° 001-2012-MINAM).", UrlRecurso = "/uploads/material/resumen-reglamento-raee.pdf", FechaPublicacion = DateTime.Today.AddDays(-12), CampanaId = null },
                new() { Titulo = "UAC supera la meta de recolección en la Semana Ambiental", Tipo = "Noticia", Descripcion = "Nota de prensa institucional sobre los resultados de la campaña.", UrlRecurso = "/uploads/material/noticia-semana-ambiental.pdf", FechaPublicacion = DateTime.Today, CampanaId = campanas[2].Id },
            };
            db.Materiales.AddRange(materiales);

            var recolecciones = new List<RecoleccionRaee>
            {
                new() { TipoResiduo = "Celulares y accesorios", CantidadKg = 8.50m, LugarRecoleccion = "Campus Ciudad Universitaria - Módulo A", Fecha = campanas[0].Fecha, CampanaId = campanas[0].Id, Observaciones = "Incluye cargadores y audífonos." },
                new() { TipoResiduo = "Computadoras y laptops", CantidadKg = 45.20m, LugarRecoleccion = "Campus Ciudad Universitaria - Módulo A", Fecha = campanas[0].Fecha, CampanaId = campanas[0].Id },
                new() { TipoResiduo = "Pilas y baterías", CantidadKg = 3.10m, LugarRecoleccion = "Campus Ciudad Universitaria - Módulo A", Fecha = campanas[0].Fecha.AddDays(1), CampanaId = campanas[0].Id },
                new() { TipoResiduo = "Cables y periféricos", CantidadKg = 12.00m, LugarRecoleccion = "I.E. Túpac Amaru", Fecha = campanas[1].Fecha, CampanaId = campanas[1].Id },
                new() { TipoResiduo = "Televisores y monitores", CantidadKg = 60.00m, LugarRecoleccion = "I.E. Túpac Amaru", Fecha = campanas[1].Fecha, CampanaId = campanas[1].Id, Observaciones = "2 televisores CRT donados por la comunidad." },
                new() { TipoResiduo = "Electrodomésticos menores", CantidadKg = 22.75m, LugarRecoleccion = "Auditorio Principal UAC", Fecha = campanas[2].Fecha, CampanaId = campanas[2].Id },
                new() { TipoResiduo = "Celulares y accesorios", CantidadKg = 5.40m, LugarRecoleccion = "Auditorio Principal UAC", Fecha = campanas[2].Fecha, CampanaId = campanas[2].Id },
                new() { TipoResiduo = "Otros", CantidadKg = 9.80m, LugarRecoleccion = "Auditorio Principal UAC", Fecha = campanas[2].Fecha, CampanaId = campanas[2].Id, Observaciones = "Componentes diversos sin identificar." },
            };
            db.Recolecciones.AddRange(recolecciones);

            db.SaveChanges();
        }
    }
}
