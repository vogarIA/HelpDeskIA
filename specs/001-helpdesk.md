# Spec 001: Sistema de tickets de soporte técnico

- Estado: borrador
- Depende de: ninguno

## 1. Objetivo

Proporcionar una aplicación web de helpdesk para gestionar solicitudes de soporte técnico mediante tickets. Los solicitantes podrán registrar y consultar sus propias incidencias, mientras que los agentes y administradores podrán trabajar en los tickets que tengan asignados.

## 2. Alcance

### Incluye

- Autenticación de usuarios mediante ASP.NET Core Identity.
- Gestión de los roles solicitante, agente y administrador.
- Creación de tickets por parte de los solicitantes.
- Consulta de tickets según las reglas de visibilidad de cada rol.
- Asignación de tickets a agentes por administradores o agentes.
- Flujo de estados `Abierto`, `En progreso` y `Cerrado`.
- Comentarios de texto en los tickets.
- Gestión administrativa de usuarios y asignación de roles.
- Notificaciones internas dentro de la aplicación.
- Interfaz web basada en Razor Pages y Bootstrap.
- Persistencia mediante SQL Server y Entity Framework Core.

### No incluye

- Archivos adjuntos.
- Prioridades de tickets.
- Categorías de tickets.
- Acuerdos de nivel de servicio (SLA).
- Notificaciones por correo electrónico.
- Informes, estadísticas o paneles avanzados.
- Integración con proveedores externos de identidad.
- Aplicación móvil o API pública independiente.

## 3. Usuarios y roles

- **Solicitante**: puede crear tickets, consultar únicamente sus propios tickets y añadir comentarios mientras estén abiertos o en progreso.
- **Agente**: puede consultar los tickets que tiene asignados, añadir comentarios, cambiar su estado y asignar tickets a agentes.
- **Administrador**: puede gestionar usuarios, asignar los roles solicitante, agente y administrador, consultar los tickets que tenga asignados y realizar las acciones permitidas a un agente.

## 4. Requisitos funcionales

<!-- Cada requisito con ID para que las tareas lo referencien. -->

- **RF-1** El sistema debe permitir a los usuarios autenticarse mediante cuentas locales gestionadas con ASP.NET Core Identity.
- **RF-2** El sistema debe permitir identificar a cada usuario con uno de los roles `Solicitante`, `Agente` o `Administrador`.
- **RF-3** El sistema debe permitir a un solicitante crear un ticket con un título y una descripción.
- **RF-4** El sistema debe crear los nuevos tickets con estado `Abierto`.
- **RF-5** El sistema debe permitir a un solicitante consultar únicamente los tickets que ha creado.
- **RF-6** El sistema debe permitir a un solicitante añadir comentarios de texto a sus tickets mientras no estén cerrados.
- **RF-7** El sistema debe permitir a un agente consultar únicamente los tickets que tiene asignados.
- **RF-8** El sistema debe permitir a un agente añadir comentarios de texto a sus tickets asignados mientras no estén cerrados.
- **RF-9** El sistema debe permitir a los agentes cambiar el estado de sus tickets asignados entre `Abierto`, `En progreso` y `Cerrado`, respetando las reglas de autorización.
- **RF-10** El sistema debe permitir a un administrador gestionar los usuarios registrados.
- **RF-11** El sistema debe permitir a un administrador asignar y modificar los roles de los usuarios.
- **RF-12** El sistema debe permitir a un administrador asignar tickets a agentes.
- **RF-13** El sistema debe permitir a un agente asignar tickets a otros agentes cuando tenga autorización para realizar dicha acción.
- **RF-14** El sistema debe registrar la fecha de creación y la fecha de última actualización de cada ticket.
- **RF-15** El sistema debe conservar el historial de comentarios de cada ticket, indicando el autor y la fecha de publicación.
- **RF-16** El sistema debe mostrar notificaciones internas al usuario cuando se produzca un evento relevante en un ticket que pueda consultar.
- **RF-17** El sistema debe impedir que un usuario consulte o modifique tickets que no puede ver según su rol y asignación.

## 5. Requisitos no funcionales

- **RNF-1** La aplicación debe implementarse como un proyecto Razor Pages sobre .NET 10.
- **RNF-2** La persistencia debe utilizar SQL Server mediante Entity Framework Core.
- **RNF-3** Las contraseñas y credenciales deben gestionarse mediante los mecanismos seguros de ASP.NET Core Identity.
- **RNF-4** Las operaciones que modifiquen tickets, comentarios, usuarios o roles deben requerir autenticación y autorización por rol.
- **RNF-5** La interfaz debe utilizar Bootstrap y ser usable en pantallas de escritorio y dispositivos móviles.
- **RNF-6** Las validaciones de entrada deben ejecutarse en el servidor y mostrar mensajes comprensibles al usuario.
- **RNF-7** Las relaciones entre usuarios, tickets y comentarios deben mantener integridad referencial en la base de datos.

## 6. Modelo de datos

| Entidad | Campo | Tipo | Reglas |
|---------|-------|------|--------|
| Usuario | Id | string | Clave gestionada por ASP.NET Core Identity |
| Usuario | Nombre de usuario | string | Obligatorio, único |
| Usuario | Correo electrónico | string | Obligatorio, único y validado |
| Usuario | Roles | relación | Uno o varios roles gestionados por Identity |
| Ticket | Id | int | Clave primaria, autogenerada |
| Ticket | Título | string | Obligatorio |
| Ticket | Descripción | string | Obligatoria |
| Ticket | Estado | enum | `Abierto`, `En progreso` o `Cerrado` |
| Ticket | SolicitanteId | string | Obligatorio; referencia a Usuario |
| Ticket | AgenteAsignadoId | string | Opcional hasta que se asigne; referencia a Usuario con rol agente o administrador |
| Ticket | FechaCreación | datetime | Obligatoria, se establece al crear |
| Ticket | FechaActualización | datetime | Obligatoria, se actualiza al modificar |
| Comentario | Id | int | Clave primaria, autogenerada |
| Comentario | TicketId | int | Obligatorio; referencia a Ticket |
| Comentario | AutorId | string | Obligatorio; referencia a Usuario |
| Comentario | Texto | string | Obligatorio |
| Comentario | FechaCreación | datetime | Obligatoria, se establece al publicar |
| Notificación | Id | int | Clave primaria, autogenerada |
| Notificación | UsuarioId | string | Obligatorio; destinatario de la notificación |
| Notificación | TicketId | int | Obligatorio; referencia al ticket relacionado |
| Notificación | Mensaje | string | Obligatorio |
| Notificación | Leída | bool | Valor inicial `false` |
| Notificación | FechaCreación | datetime | Obligatoria, se establece al crear |

## 7. Interfaces

<!-- Endpoints, pantallas, comandos CLI o funciones públicas. -->

- **Página de inicio de sesión** → permite autenticarse con correo o nombre de usuario y contraseña.
- **Página de registro** → permite registrar una cuenta de solicitante, si el registro público está habilitado.
- **Panel principal** → muestra los tickets visibles para el usuario autenticado y sus notificaciones internas pendientes.
- **Página de creación de ticket** → recibe título y descripción; crea un ticket en estado `Abierto`.
- **Página de detalle de ticket** → muestra los datos del ticket, los comentarios y las acciones autorizadas para el usuario.
- **Formulario de comentario** → recibe texto y lo asocia al ticket visible para el usuario.
- **Formulario de asignación** → permite a un agente autorizado seleccionar el agente destinatario del ticket.
- **Formulario de cambio de estado** → permite a un agente autorizado cambiar el estado del ticket.
- **Página de gestión de usuarios** → permite a un administrador consultar usuarios y modificar sus roles.
- **Página de notificaciones** → muestra las notificaciones internas del usuario y permite marcarlas como leídas.

## 8. Criterios de aceptación

<!-- Formato Dado / Cuando / Entonces. Cada criterio se convierte en al menos un test. -->

- **CA-1** Dado un usuario autenticado con rol solicitante, cuando crea un ticket con título y descripción válidos, entonces el sistema lo guarda asociado a dicho usuario y con estado `Abierto`.
- **CA-2** Dado un solicitante autenticado, cuando consulta su panel, entonces solo visualiza los tickets que ha creado.
- **CA-3** Dado un solicitante autenticado, cuando intenta acceder a un ticket creado por otro solicitante, entonces el sistema deniega el acceso.
- **CA-4** Dado un ticket no cerrado visible para su solicitante, cuando el solicitante publica un comentario válido, entonces el comentario aparece asociado al ticket con su autor y fecha.
- **CA-5** Dado un agente autenticado, cuando consulta su panel, entonces solo visualiza los tickets que tiene asignados.
- **CA-6** Dado un agente autorizado, cuando asigna un ticket a otro agente, entonces el ticket queda asociado al agente seleccionado y se genera una notificación interna.
- **CA-7** Dado un agente autorizado, cuando cambia un ticket de `Abierto` a `En progreso`, entonces el estado se actualiza y se registra la fecha de modificación.
- **CA-8** Dado un ticket cerrado, cuando un usuario intenta añadir un comentario, entonces el sistema rechaza la operación.
- **CA-9** Dado un administrador autenticado, cuando modifica el rol de un usuario, entonces el nuevo rol queda aplicado en las siguientes comprobaciones de autorización.
- **CA-10** Dado un usuario con una notificación pendiente, cuando abre la página de notificaciones, entonces puede visualizarla y marcarla como leída.
- **CA-11** Dado un usuario no autenticado, cuando intenta acceder a una página protegida, entonces el sistema lo redirige al inicio de sesión.
- **CA-12** Dado un formulario con datos obligatorios inválidos, cuando se envía, entonces el sistema no persiste los datos y muestra errores de validación.

## 9. Casos límite y errores

- Si el título o la descripción están vacíos, el sistema debe rechazar la creación del ticket.
- Si un usuario intenta modificar un ticket que no puede consultar, el sistema debe denegar la operación sin revelar sus datos.
- Si se intenta asignar un ticket a un usuario que no tiene rol de agente o administrador, el sistema debe rechazar la asignación.
- Si se intenta añadir un comentario a un ticket cerrado, el sistema debe rechazarlo.
- Si un agente intenta consultar un ticket no asignado a él, el sistema debe denegar el acceso según las reglas de visibilidad.
- Si el agente asignado se desactiva o deja de tener un rol válido, el sistema debe impedir nuevas asignaciones inválidas y permitir la gestión administrativa del ticket.
- Si el usuario intenta cambiar un estado a un valor no definido, el sistema debe rechazar la solicitud.
- Si una operación de persistencia falla, el sistema debe mostrar un error controlado y no confirmar la operación como completada.
- Si una notificación ya está marcada como leída, volver a marcarla como leída no debe producir un error.

## 10. Preguntas abiertas

- ¿El registro de nuevos solicitantes estará abierto al público o solo los administradores podrán crear usuarios?
- ¿Debe un administrador poder consultar todos los tickets o únicamente los tickets que tenga asignados como agente?
- ¿Qué eventos concretos deben generar notificaciones internas en el MVP?
- ¿Debe permitirse que los agentes asignen tickets sin asignar y reasignen tickets de otros agentes?
- ¿Debe un solicitante poder cerrar manualmente su propio ticket o el cierre será responsabilidad de un agente?
