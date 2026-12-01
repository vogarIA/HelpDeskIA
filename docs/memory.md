# Memoria del proyecto

> Claude lee este archivo al inicio de cada sesión y lo actualiza al terminar cada tarea
> o cuando el usuario toma una decisión. Las entradas nuevas van arriba en cada sección.
> Formato de fecha: AAAA-MM-DD.

## Estado actual
- Spec activo: ninguno
- Última tarea completada: notificaciones internas a todos los usuarios al crear tickets.
- Siguiente paso: ninguno para esta tarea.

## Specs
| ID | Nombre | Estado | Tareas |
|----|--------|--------|--------|

## Decisiones
<!-- Respuestas del usuario a preguntas y elecciones de diseño. Una por entrada. -->
<!-- - AAAA-MM-DD · [spec 001] Pregunta → Decisión. Motivo. -->
- 2026-11-30 · [notificaciones] Creación de tickets → La notificación interna se envía a todos los usuarios registrados, sin filtrar por rol ni agente asignado.
- 2026-11-30 · [autenticación] Inicio de sesión → Se utiliza la interfaz predeterminada de ASP.NET Core Identity mediante `/Identity/Account/Login`, con cookies y cuentas locales.
- 2026-11-30 · [tickets] Prioridad → Cada ticket tiene un nivel `D`, `C`, `B`, `A`, `S` o `S+`; `D` es la prioridad predeterminada y `S+` representa extrema urgencia.
- 2026-11-26 · [configuración] Base de datos → SQL Server LocalDB `(localdb)\MSSQLLocalDB`, base `HelpDeskIA`, autenticación Windows, `Trusted_Connection=True` y `TrustServerCertificate=True`.
- 2026-11-26 · [configuración] Migraciones → EF Core 10 con `Microsoft.EntityFrameworkCore.Design`; la aplicación usa `MigrateAsync()` y la migración inicial se guarda en `Data/Migrations`.
- 2026-10-31 · [rules] Stack base → C# 14, .NET 10, aplicación web con ASP.NET Core, Bootstrap 5 en el frontend.
- 2026-10-31 · [rules] Arquitectura → patrón N capas.
- 2026-10-31 · [rules] Modelo de interfaz → ASP.NET Core MVC con vistas Razor.
- 2026-10-31 · [rules] Principios obligatorios → todo el código debe ser mantenible, idempotente y escalable (criterios concretos en rules.md §4).
- 2026-10-31 · [rules] Idioma de los nombres → mixto: el negocio en español y la mecánica técnica en inglés (tabla en rules.md §2.1). Se aplican las convenciones de mayúsculas estándar de C#.
- 2026-10-31 · [rules] Comentarios y mensajes de commit → en español.
- 2026-10-31 · [rules] Base de datos → SQL Server.
- 2026-10-31 · [rules] Acceso a datos → Entity Framework Core 10 con migraciones. El `DbContext` solo vive en la capa de datos, detrás de repositorios.
- 2026-10-31 · [rules] Nombre del proyecto → ComercioWeb.
- 2026-10-31 · [rules] Estructura de capas → Web, Negocio, Datos y Entidades. Las interfaces de repositorio viven en Negocio y las implementa Datos (rules.md §3).
- 2026-10-31 · [rules] Carpetas dentro de cada proyecto → organizadas por tipo (rules.md §3.4).
- 2026-10-31 · [rules] Framework de pruebas → xUnit.
- 2026-10-31 · [rules] Simulación en pruebas → NSubstitute.
- 2026-10-31 · [rules] Nombres en la base de datos → convención por defecto de EF Core: tablas en PascalCase plural y columnas iguales a las propiedades.
- 2026-10-31 · [rules] Claves primarias → `int` IDENTITY. Las URLs visibles usan un campo `UrlId` con un ULID; el `Id` interno no se expone. ULID con la librería `Ulid` de Cysharp, guardado como `CHAR(26)` con índice único y generado en la capa de negocio (rules.md §3.3).
- 2026-10-31 · [rules] Errores esperados → patrón Result propio en la capa de negocio. Las excepciones solo se usan para fallos inesperados, con un manejador global (rules.md §5.1).
- 2026-10-31 · [rules] Validación → Data Annotations en los ViewModels con validación en el cliente (jQuery Validation de la plantilla MVC) y reglas de negocio en los servicios mediante Result (rules.md §5.2).
- 2026-10-31 · [rules] Autenticación → ASP.NET Core Identity con cookies y vistas MVC propias.
- 2026-10-31 · [rules] Autorización → roles con permisos más permisos directos por usuario (se suman, sin denegar). Tablas propias `Permisos`, `RolPermisos` y `UsuarioPermisos`. Cada endpoint exige `[TienePermiso]` o `[AllowAnonymous]` explícito, todo está cerrado por defecto (rules.md §3.5).
- 2026-10-31 · [rules] Verificación de permisos en endpoints → doble: una prueba en el nuevo proyecto `ComercioWeb.Web.Tests` y una comprobación al arrancar en `Program.cs`, ambas con la misma clase verificadora.
- 2026-10-31 · [rules] Aplicación de cambios de permisos → se actualiza el `SecurityStamp` de los usuarios afectados y la cookie se revalida cada 5 minutos (configurable).
- 2026-10-31 · [rules] `Usuario` y `Rol` → viven en Entidades y heredan de `IdentityUser<int>` e `IdentityRole<int>` (paquete `Microsoft.Extensions.Identity.Stores`).
- 2026-10-31 · [rules] Claves de Data Protection → en SQL Server mediante EF Core, para poder escalar a varias instancias.
- 2026-10-31 · [rules] Campos comunes → auditoría y borrado lógico mediante la clase base `EntidadAuditable`, un interceptor de EF Core y un filtro global. Fechas en UTC (rules.md §3.3).
- 2026-10-31 · [rules] Logs → solo `ILogger` nativo con mensajes estructurados (rules.md §5.3).
- 2026-10-31 · [rules] Versiones → la versión de SQL Server en producción aún no está definida; se usa el nivel de compatibilidad 160 (2022). xUnit v3 (paquete `xunit.v3`), Bootstrap 5.3.x y paquetes de Microsoft en 10.x.
- 2026-10-31 · [rules] Estilo de C# → nullable activado, advertencias como errores, namespaces de archivo, constructores primarios, clases sealed, métodos de máximo 30 líneas y 4 parámetros, llaves siempre (rules.md §5.4).

## Aprendizajes
<!-- Cosas descubiertas al implementar que conviene recordar: errores, trucos, limitaciones. -->
<!-- - AAAA-MM-DD · [T-003] Descripción breve. -->
- 2026-11-26 · [configuración] `dotnet-ef` no estaba instalado; se instaló la herramienta oficial 10.0.0 para generar y aplicar la migración inicial.
- 2026-11-30 · [tickets] La prioridad se almacena como entero en `Tickets.Priority` mediante la migración `AddTicketPriority`; los tickets existentes quedan con prioridad `D`.

## Pendientes y dudas abiertas
<!-- Preguntas que quedaron sin resolver o deuda técnica detectada. -->
- Definir la versión de SQL Server en producción y, si es posterior a 2022, subir el nivel de compatibilidad en rules.md.
