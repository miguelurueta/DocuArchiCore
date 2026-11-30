# Exploración que sustenta el cambio

Estado: propuesta de una herramienta nueva; no implementada. Revisión local del
30-11-2026. Este archivo consolida lo acordado y distingue evidencia existente,
decisiones propuestas y verificaciones que debe ejecutar la implementación.

## Necesidad y acuerdos de la conversación

1. La persona necesita construir y revisar Administración, sus perfiles,
   permisos y relaciones sin dominar SQL ni la estructura de siete tablas.
2. El asistente debe admitir el caso OCR y definir otras opciones de menú:
   nombre, ValueNode, padre, pantalla/contenedor, ruta, icono, orden y permiso.
3. Se necesitan perfil nuevo o perfil existente, asignación individual, motivo,
   reactivación explícita y explicación del impacto sobre perfiles compartidos.
4. Todo el recorrido se realiza en HTML. Se descartó React porque no está
   disponible en este contexto. No exigir Node, Vite ni una aplicación React
   para usar la herramienta; PowerShell sirve la interfaz local.
5. Una conexión preconfigurada ya identifica servidor y base: no preguntar otra
   vez «ambiente». Mostrar esos datos al operador autorizado sin credenciales.
6. Leer estado real y generar SQL/reporte HTML. El DBA ejecuta el SQL manualmente;
   ni el navegador ni el servidor local realizan DDL, DML, seeds o reparaciones.
7. El permiso de menú no reemplaza la autorización de las APIs ni crea rutas
   React. La herramienta debe explicar esos límites al entregar el paquete.
8. Este turno crea artefactos OpenSpec. No autoriza instalación de dependencias,
   ejecución SQL, publicación, creación de Jira ni cambios en repos hermanos.
9. Aclaración posterior del usuario: la herramienta no debe compilarse con la
   API principal. Se exige separación de arranque, dependencias y publicación,
   además de excluirla de los globs del SDK Web en el proyecto raíz.

## Fuentes inspeccionadas

Rutas relativas al coordinador; las que comienzan por `../` son contexto de
repos hermanos, no archivos que se modificarán.

| Fuente | Hallazgo relevante |
|---|---|
| `Docs/Architecture/Administracion/Core/README.md` y prompts BE-01..03/QA-01 | DDL y seeds por DBA; lectura RBAC, JWT y menú implementados; CRUD administrativo excluido de la fase inicial. |
| `Docs/Architecture/Administracion/Sql/01-admin-rbac-menu-base.sql` | Cinco tablas RBAC; usuarios y menú ya existentes; claves compuestas; auditoría de última asignación/revocación, no historial completo. |
| `Docs/Architecture/Administracion/Sql/02-admin-menu-procesamiento-documental-ocr.sql` | Plantilla específica de dos nodos OCR y perfil ADMIN_MENU_CONSULTA con cuatro permisos; precondiciones, IDs propuestos y ROLLBACK. |
| `Docs/Architecture/Administracion/Sql/03-admin-menu-asignacion-usuario.sql` | Asignación específica de ADMIN_MENU_CONSULTA; no es un generador de perfiles arbitrarios. Reactivación requiere parámetro explícito. |
| `Docs/Architecture/Administracion/Core/MANUAL-PASO-A-PASO-PERFIL-RBAC-MENU-OCR-ALMACENAMIENTO.md` | Recorrido operativo de 17 secciones, conexiones, auditoría, verificación y limitaciones. |
| `Docs/Architecture/Administracion/Core/Prototipos/asistente-rbac-terminal.html` | Demostración local de nuevo menú, padre, ruta, presentación, permisos/perfil y asignación. No consulta BD y su SQL es parcial. |
| `../MiApp.Repository/Repositorio/Administracion/Seguridad/Rbac/IRbacPermissionRepository.cs` | Resolución por alias y relaciones activas; requisitos OR por nodo; falla cerrado ante fuente no disponible. |
| `../MiApp.Services/Service/Home/Menu/MenuL.cs` | Conserva ancestros; consulta WF o DA en esos módulos y sin filtro de tipo en Gestor Documental. Un contenedor con permiso propio puede quedar visible sin hijos. |
| `../MiApp.Repository/Repositorio/Home/Menu/MenuR.cs` | Filtro TipoModulo antes del RBAC; orden por padre y Orden. |
| `../MiApp.Services/Service/Seguridad/Autorizacion/Constructoras/AdministracionClaimsProvider.cs` e `InicioModuloGestorL.cs` | ADM_* se emiten en login de Gestión con identidad/alias de servidor; un JWT anterior no se actualiza por cambios SQL. |
| `../DocuArchi.Api/Controllers/Account/MenuController.cs` | Identidad desde ICurrentUserService; el userId que envía la UI no selecciona al usuario autenticado. |
| Servicios `StorageProcessingAdministrationService` y `StorageProcessingBackfillService` | Permiso actual gd.manager.configuracion; no consumen el nuevo permiso de menú OCR. |
| `D:/imagenesda/React/DocuArchiCore.react/src/modules/dashboard/` | Sidebar/buildMenuTree soportan jerarquía; useMenuItems usa caché de cinco minutos. Solo contexto: la nueva herramienta no depende de ese checkout. |
| `D:/imagenesda/React/DocuArchiCore.react/src/app/routes/routes.tsx` | No se observaron rutas administrativas durante la exploración; no certificar disponibilidad futura por esa observación histórica. |
| `Tools/e2e-agent/src/mysqlQuery.ps1` | Existe carga de MySql.Data, pero el helper acepta SQL libre y puede ejecutar mysql.exe: no exponerlo como endpoint HTTP. Su transporte es referencia, no contrato seguro reutilizable directamente. |
| `Tools/e2e-agent/src/scrum453MysqlBatch.ps1` | Carga un proveedor net45 y ejecuta escrituras en fixtures delimitados. No reutilizar ese ejecutor en la herramienta de lectura. |
| `DocuArchiCore.csproj` y `../MiApp.Repository/MiApp.Repository.csproj` | MySql.Data 9.5.0; proyectos net10.0. No se encontró MySqlConnector como dependencia de este alcance. |
| `DocuArchiCore.csproj`, `Directory.Build.props`, `DocuArchiCore.sln` y `../DocuArchi.Api/DocuArchi.Api.csproj` | El proyecto raíz es SDK Web y excluye otras herramientas por carpeta. No existe aún exclusión de administracion-local; la API es un proyecto hermano separado. Prever exclusión explícita de items y verificar publish, no solo la extensión .ps1. |

## Modelo y efecto de las relaciones

```text
remit_dest_interno ── adm_usuario_perfil ── adm_perfil
                                             │
                                    adm_perfil_permiso
                                             │
                                         adm_permiso
                                             │
                                     adm_menu_permiso
                                             │
                                     ra_menu_principal
                                      padre → hijos
```

Agregar un permiso a un perfil compartido alcanza a todos sus usuarios activos.
Revocar un perfil no elimina permisos que otra asignación aún conceda. Una
revocación corresponde al par usuario/perfil, no al usuario globalmente.

Los IDs propuestos 900004/900005 no están reservados para todos los ambientes.
ValueNode no es un ID numérico y su unicidad debe comprobarse, incluso si el
esquema legacy no tiene una restricción única sobre esa columna.

## Entorno observado y decisión de compatibilidad

- Windows PowerShell está disponible; `pwsh` no se detectó en PATH durante la
  exploración. El uso debe funcionar con Windows PowerShell 5.1 de 64 bits.
- Existe caché local de MySql.Data 6.9.12, 9.4.0 y 9.5.0. Su mera presencia no
  acredita compatibilidad de cada binario con cada runtime/servidor.
- El doctor deberá comprobar un proveedor **aprobado y explícito**, runtime,
  dependencias y conexión. No cargar a ciegas el DLL net10 del API en PowerShell
  5.1 ni degradar automáticamente a 6.9.12; no descargar ni cambiar TLS.
- PowerShell 7 queda como compatibilidad adicional solo si se ensaya con un
  proveedor aprobado. No es prerrequisito para el operador inicial.

## Evidencia existente y límites

El reporte de SCRUM-453 en
`Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/Implementacion/Menu-Administrativo/Evidencias/verificacion-sql-menu.json`
registra 19 casos sobre MySQL 5.7.44 aislado y fixtures sintéticos. El prototipo
se revisó en Chromium, incluidos validaciones, revocaciones y 320px. Ninguna de
esas comprobaciones prueba un servidor PowerShell real, endpoints nuevos,
escrituras reales, compatibilidad MySQL 5.1 o la seguridad de una herramienta
todavía no implementada. No se reutilizan como PASS del cambio nuevo.

## Decisiones que evitan ampliar el alcance

- Un repositorio de implementación: DocuArchiCore, bajo Tools.
- Plan nuevo: un nodo personalizado bajo un contenedor existente; pantalla o
  contenedor. El preset OCR puede preparar sus dos nodos si faltan. No edición
  arbitraria, importación de SQL, creación de usuarios ni asignación masiva.
- Lecturas directas con cuenta SELECT e identidades seleccionadas para auditoría;
  eso no autentica a esa persona en la aplicación. La revisión final del DBA
  vincula el operador y la autorización del cambio.
- Alias/base aislada confirmada por configuración local autorizada. Bases
  compartidas sin frontera de organización demostrable quedan bloqueadas.
- Registro de APIs de producto y rutas React sigue en sus desarrollos propios.
  Un menú nuevo no certifica que su destino exista.

## Pendientes del ambiente, sin cambiar el diseño

Asignar SCRUM real, conexión/alias aprobados, proveedor compatible, cuenta SELECT,
IDs de menú reservados y puerto loopback disponible. Son datos de despliegue:
ninguno se inventa ni se incluye como secreto en estos artefactos.
