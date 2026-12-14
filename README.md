# EcoRAEE UAC

Aplicativo web para la gestión y sensibilización del manejo de Residuos de Aparatos Eléctricos y
Electrónicos (RAEE) en la Universidad Andina del Cusco.

Proyecto de **Responsabilidad Social Universitaria — Unidad 03**, curso de Arquitectura Orientada a
Servicios. Docente: Mtro. Ing. Luis Alvaro Monzón Condori.

## Módulos

- **Campañas ambientales** — nombre, fecha, lugar, responsable y descripción; estado calculado
  automáticamente (Planificada / En curso / Finalizada).
- **Participantes** — estudiantes, docentes y ciudadanos beneficiarios, vinculados a su campaña.
- **Material educativo** — infografías, videos, documentos PDF y noticias, con subida real de archivos.
- **Recolección RAEE** — tipo de residuo, cantidad en Kg, lugar y fecha.
- **Reportes e indicadores** — gráficos (Chart.js) y exportación a CSV para la Comisión de RSU.

## Tecnologías

ASP.NET Core .NET 8 (MVC) · Entity Framework Core + Pomelo.EntityFrameworkCore.MySql · MySQL 8 ·
Bootstrap 5 · Chart.js · Docker / Docker Compose.

## Cómo ejecutarlo

Requiere Docker (o Podman + `podman-compose`).

```bash
git clone <url-de-este-repositorio>
cd EcoRAEE-UAC
docker compose up -d --build
```

El aplicativo queda disponible en **http://localhost:8095**. MySQL también se expone, de forma
opcional, en el puerto `3308` del equipo, por si se quiere inspeccionar con un cliente externo.

También se incluye un panel de control:

```bash
./ejecutar_final.sh
```

Para apagar el sistema conservando los datos: `docker compose down`. Para apagarlo y borrar los
datos: `docker compose down -v`.

## Acceso al sistema

El módulo **Campañas** (lista y detalle) es público: cualquier visitante lo puede ver sin iniciar
sesión, ya que ese es justamente el fin de difusión del proyecto. Para inscribirse como
participante, o para administrar el sistema, sí se requiere una cuenta:

- **Administrador** — control total de los cinco módulos (crear, editar y eliminar en Campañas,
  Participantes, Material educativo, Recolección RAEE y Reportes).
- **Usuario** — además de ver las campañas, puede usar el botón **«Inscribirme»** en el detalle de
  una campaña para registrarse a sí mismo como participante. No accede a los demás módulos.

Cuentas de prueba ya sembradas:

| Rol | Correo | Contraseña |
|---|---|---|
| Administrador | `admin@ecoraee.uac` | `Admin@2026` |
| Usuario | `usuario@ecoraee.uac` | `Usuario@2026` |

## Estructura del repositorio

```
EcoRAEEUAC/           Código fuente (controladores, modelos, vistas, Dockerfile)
docker-compose.yml    Orquestación de los dos servicios (MySQL + aplicativo web)
schema_bd.sql         Modelo físico de la base de datos (DDL, generado desde MySQL en ejecución)
datos_iniciales.sql   Datos de ejemplo
ejecutar_final.sh      Script de control (levantar, probar, generar los .sql, apagar)
capturas/             Evidencias del sistema en funcionamiento
```

## Documentación

- `INFORME_FINAL.docx` — informe final del proyecto.
- `MANUAL_DE_USUARIO.pdf` — guía de uso de cada módulo.
- `EcoRAEE_UAC_Sustentacion.pptx` — presentación de sustentación.

## Verificación

El sistema cuenta con una suite de pruebas automatizadas (60 casos) que valida el CRUD de los cinco
módulos, la subida de archivos, las reglas de negocio, el acceso público a Campañas, el control de
acceso por rol (Administrador / Usuario) y la autoinscripción del Usuario como participante. Todos
los casos superados.

## Autor

Huillca Monterola Aderly Aldair, Suárez Condori Juan Gabriel — Ingeniería de Sistemas, Universidad
Andina del Cusco.
