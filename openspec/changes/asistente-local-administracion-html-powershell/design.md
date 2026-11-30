## Context

Ver [proposal.md](proposal.md) y [exploracion.md](exploracion.md). El RBAC y los
scripts existentes resuelven el caso OCR, pero el prototipo usa fixtures y
plantillas parciales. La implementación debe convertir ese recorrido en una
herramienta local de lectura y preparación de archivos, preservando la ejecución
manual del DBA y el contrato del producto.

El contexto de repos hermanos y React es exclusivamente de lectura. No es un
cambio multirrepositorio. No se modifican `MenuL`, controllers, DI, configuración
productiva ni fuentes React. Las restricciones de las APIs de producto en
`openspec/context/OPSXJ_BACKEND_RULES.md` permanecen en sus propios alcances.

## Goals / Non-Goals

**Goals:** dos entradas visibles, `iniciar-asistente.ps1` y `asistente.html`;
preguntas íntegramente web; lectura real con alcance confirmado; planes
explicables; SQL completo y reportes revisables; verificación posterior sin
ejecución de escrituras desde la herramienta.

**Non-Goals:** un servidor multiusuario, exposición LAN, CRUD remoto, motor de
SQL libre, ejecución de paquetes, instalación automática, administrador universal,
autenticación de producto/JWT, migración RBAC legacy ni pantallas de negocio.

## Decisions

### D-01 Entrega autónoma y dependencias comprobadas

Usar Windows PowerShell 5.1 x64, HTML/CSS/JavaScript nativo y `HttpListener` en
loopback. PowerShell 7 solo se declara compatible si se ejecuta su matriz.
Reutilizar el conocimiento de MySql.Data ya presente, con ruta de proveedor y
dependencias aprobadas/configuradas explícitamente. El doctor comprueba carga,
versión, consultas tipadas, codificación y conexión antes de habilitar operación.
No descargar paquetes, compilar repos hermanos ni instalar runtimes al iniciar.
No habilitar TLS inseguro o reintentar con SSL desactivado automáticamente.

Se descartan React/Vite/Node como dependencias de uso. También se descarta invocar
el helper mysqlQuery expuesto por HTTP porque acepta SQL libre y tiene fallback
por proceso externo. La herramienta utiliza comandos ADO.NET parametrizados de
un catálogo cerrado. No necesita compilar proyectos .NET para cada ejecución.

Organización propuesta, sin crear estos archivos en la fase de especificación:

```text
Tools/administracion-local/
  iniciar-asistente.ps1
  asistente.html
  src/
    ServidorLocal.ps1       # lifecycle, sesión, rutas y límites
    Diagnostico.ps1         # envelope, códigos y correlación
    ConsultasRbac.ps1       # catálogo fijo de lecturas parametrizadas
    PlanRbac.ps1            # validación, diff e impacto
    PaquetesSql.ps1         # plantillas y exportación delimitada
    InformesHtml.ps1        # reporte estático y codificación
  config/conexiones.example.json
  tests/                   # assertions PowerShell y QA de navegador
  README.md
```

Los módulos internos evitan un script monolítico; no añaden pasos al operador.

**Separación obligatoria de la API principal (RQ-25):** la herramienta se inicia
y distribuye por separado. No se agrega ningún proyecto a DocuArchiCore.sln ni
ProjectReference desde/hacia los proyectos productivos; tampoco DI, endpoints
en DocuArchi.Api ni una dependencia de la API en ejecución. El proveedor aprobado
debe estar disponible de forma independiente, sin leer DLL de bin/obj de la API
ni ejecutar dotnet build/publish para arrancar el asistente.

El SDK Web del proyecto raíz puede descubrir archivos bajo Tools por glob,
especialmente configuraciones JSON, aunque PowerShell no se compile como C#.
La implementación añadirá una exclusión específica de
`Tools/administracion-local/**` para Compile, Content, EmbeddedResource y None
en `DocuArchiCore.csproj`, siguiendo sus exclusiones existentes. No modificar
globalmente otros Tools ni la configuración de los repos hermanos. Comprobar
items evaluados y manifiesto de publicación con archivos representativos
PS/HTML/JSON/DLL: ninguno debe quedar en compilación, salida o publicación del
producto. El paquete local se entrega desde su propia carpeta.

### D-02 Host local y sesión de operador

Escuchar únicamente `127.0.0.1:<puerto>`. Prohibir wildcard, LAN, CORS y cambios
automáticos de firewall/URL ACL. Si el puerto no está disponible o requiere
provisionamiento, mostrar diagnóstico y terminar; el operador puede elegir otro
puerto permitido o solicitar al administrador el provisionamiento explícito.

Generar secreto de arranque aleatorio de 256 bits, de un uso y duración 120s,
transportado en el fragmento de la URL local y retirado inmediatamente del historial
por la UI tras usarlo. No enviarlo en query, logs ni reportes. El bootstrap crea
cookie HttpOnly/SameSite=Strict y token CSRF de sesión en memoria; no localStorage.
Todos los accesos de datos validan sesión, Host exacto, origen permitido y, en
POST, CSRF y content type. El endpoint bootstrap valida el secreto y origen.
Los GET del navegador que no envían Origin siguen exigiendo Host/loopback y,
para datos, sesión; un Origin presente debe coincidir. Los POST exigen Origin
exacto, sin aceptar su ausencia como autorización. Probar ambas condiciones.
La página estática inicial no contiene secretos de conexión ni datos reales.
Proteger también frente a rebinding y acceso desde otra página/local process.

Límites: 64 KiB por JSON, 15s por consulta DB, 200 filas por página de catálogo,
10 MiB por paquete y 30 min de inactividad por sesión. La implementación debe
restringir archivos estáticos a la página conocida, no servir el workspace.
Ctrl+C/cierre libera listener, conexiones, sesión, secretos y planes temporales.
Abrir el navegador solo con opción explícita del iniciador; la consola también
ofrece la URL local al operador. No prometer aislamiento frente a malware bajo
la misma cuenta del sistema operativo.

### D-03 Conexiones y consultas estrictamente de lectura

`conexiones.local.json`, ignorado por Git y protegido para el operador, contiene
IDs/etiquetas, host/base esperados, evidencia de aislamiento y referencia a una
variable de entorno de credencial SELECT; el valor secreto no va en el JSON.
Validar metadatos contra MySqlConnectionStringBuilder y `SELECT DATABASE()`:
el cliente solo envía un connectionId conocido, nunca host/DSN/SQL/tabla/alias.
No importar appsettings, github.token ni credenciales de E2E por conveniencia.

La cuenta debe tener SELECT sobre las tablas necesarias e information_schema.
Sin CREATE/INSERT/UPDATE/DELETE, procedimientos ni permisos de administración.
La herramienta tampoco llama ExecuteNonQuery/DDL/DML: incluso ensayo con
ROLLBACK se limita a un archivo. No aceptar SQL enviado por el navegador.

Catálogo de lecturas: salud/esquema; búsqueda exacta acotada de usuario;
perfiles/permisos; asignaciones; árbol y asociaciones; comprobación de IDs
reservados; permisos efectivos e impacto de un perfil. Resolver esquemas/columnas
por allowlist del servidor. SQL compatible con legado, sin JSON_OBJECT, CTE,
SIGNAL ni información de passwords/hashes/firmas. Cuenta SELECT no implica
compatibilidad de esquema: validar tipos, motor, claves, unicidad y aislamiento.
Si una base comparte organizaciones sin clave/alcance probado, bloquearla.

### D-04 Plan del cambio separado del transporte

Recorridos: `ocr-completo`, `nuevo-menu`, `asignar-perfil` y `verificar`.
Construir un modelo canónico del plan con filas existentes, propuestas, diff,
advertencias, actores elegidos, motivo y hechos no comprobables. El plan no
contiene credenciales, SQL libre ni nombres de rutas de archivo del cliente.

Nuevo menú: un nodo bajo contenedor ADM existente, activo y sin ciclos. Validar
nombre 1..70, ValueNode ADM- estable/único hasta 70, ruta interna hasta 300
solo para pantallas, icono de allowlist y orden entero 0..9999. Un contenedor
lleva ruta vacía. No crear rutas React por registrar el nodo.

Permiso: existente activo o código nuevo `ADM_DOMINIO_CAPACIDAD` hasta 120,
no duplicado. Un código nuevo queda como capacidad propuesta para revisión del
desarrollo; no afirmar que una API lo comprueba. Asociar un permiso de entrada
por nodo; mostrar OR para las asociaciones existentes, sin inventar AND.

Perfil: existente activo o perfil nuevo con código hasta 80. La propuesta nueva
agrega ADM_MENU_VER y el permiso elegido; la ampliación de uno compartido muestra
recuento acotado/total e impacto sobre todos sus usuarios, con confirmación ligada
al contenido del plan. El total se obtiene en servidor, no por el tamaño de una
página. No conceder gd.manager.configuracion ni ampliar ADMINISTRADOR implícitamente.

La relación de usuario se evalúa por usuario/perfil: nueva, activa o revocada.
Conservar fechas si ya activa. Reactivación exige motivo y selección explícita;
una revocación de otro perfil no se atribuye al nuevo. El login introducido es
una identidad elegida para el cambio, no prueba de autenticación de esa persona.
Requerir motivo 1..250 y operador existente, con respaldo del estado previo.

### D-05 Snapshot, equivalencia y prevención de duplicados

Leer las filas de todas las relaciones afectadas, materializar valores tipados
y calcular SHA256 en el cliente PowerShell sobre JSON canónico estable. PlanId
aleatorio, fingerprint y versión están vinculados a connectionId y sesión.
La lectura del snapshot usa una transacción breve y consistente de solo SELECT
en tablas transaccionales, sin FOR UPDATE ni locks conservados entre preguntas.
Incluir membresías relevantes del perfil compartido, no solo una página o su
conteo; paginar internamente si es necesario para completar su huella estable.
Revalidar al exportar; si cambió cualquier fila relevante, devolver 409 y crear
una revisión nueva que invalida confirmaciones anteriores. Planes caducan a los
15 min. No reservar IDs ni simular transacciones DB manteniendo locks durante
las preguntas. No certificar ausencia de carreras después de exportar.

Para reutilizar datos exigir equivalencia de los campos administrados. Una fila
con mismo código pero otra ruta/padre/estado es un conflicto, no un UPDATE
automático. No reactivar concesiones previas excepto la relación individual
aprobada. El preset OCR resuelve por ValueNode y conserva IDs; no sustituir
códigos textualmente en scripts 02/03 para soportar otros perfiles.

### D-06 Paquete SQL completo, cerrado y ejecutado por el DBA

Emitir de plantillas tipadas las filas y relaciones realmente necesarias:
adm_permiso, adm_perfil, ra_menu_principal, adm_menu_permiso,
adm_perfil_permiso y adm_usuario_perfil. No crear usuarios ni tablas desde
la herramienta. Resolver auto-ID de perfil/permiso por código estable después
de insertar; los IDs de menú necesitan reserva explícita por DBA.

Sin IDs de menú reservados y referencia de reserva, solo exportar un borrador
marcado «no aplicable», con parámetros NULL que impiden escrituras. Nunca
inventar MAX(id)+1. Permitir exportación aplicable solo después de revalidar
colisiones, esquema y equivalencia. La confirmación de revisión no ejecuta SQL.

Salida local bajo raíz elegida al iniciar, nunca desde una ruta enviada por HTTP:

```text
<salida-local>/<planId>/
  01-resumen.html
  02-ensayo.sql
  03-verificacion.sql
  manifiesto.json
```

El ensayo incluye precondiciones de base, versiones de filas, actores y
equivalencia; DML acotado y ordenado; auditoría; verificación final y ROLLBACK.
Evitar SQL dinámico de identificadores y codificar valores sin depender de
NO_BACKSLASH_ESCAPES; comprobar representabilidad según charset real y rechazar
caracteres incompatibles. No alterar el charset para aceptar un nombre.
Todo DML está condicionado a precondiciones válidas; conflicto implica cero
escrituras. Repetir una aplicación equivalente no duplica filas ni resetea
auditoría. No utilizar DDL dentro de una supuesta transacción reversible.

El DBA configura su cliente para detenerse al primer error, ensaya, revisa los
resultados, prepara una copia con COMMIT final y repite todo el archivo. Un
COMMIT suelto tras un ROLLBACK no guarda el ensayo. Si el cliente continúa tras
errores, este procedimiento no acredita atomicidad: ante cualquier error
ROLLBACK sin continuar hasta COMMIT. Las pruebas aplican fallos intermedios y
confirman el estado desde otra conexión. No generar endpoints de aplicar SQL.

### D-07 Reportes, archivos y comprobación posterior

Reporte HTML estático autónomo sin CDN, scripts ni llamadas de red, con datos
codificados como texto: plan, impacto, diff, árbol, reservas, límites y guía de
aplicación/verificación/reversión. Puede mostrar la identidad elegida y el
servidor/base aprobados al operador autorizado; esos archivos son privados y no
se versionan. Manifiesto incluye hashes, fecha, versión de plantillas y snapshot,
sin secreto de sesión ni credenciales. Exportar a staging local, verificar todos
los archivos y renombrar/publicar el paquete completo; nunca sobrescribir otro
plan ni exponer archivos parciales. El HTTP retorna packageId, no paths absolutos.

Verificación posterior vuelve a consultar con SELECT y distingue pendiente,
coincidente y divergente; no confía en un checkbox «ya ejecutado». La herramienta
no inicia sesión de producto ni verifica pantallas por una ruta almacenada.
Indicar nuevo login Gestor Documental, caché del menú y posibilidad de 403 en
storage. Bases consultadas, SQL generado, menú recibido por producto y página
React disponible son comprobaciones distintas.

### D-08 HTTP local y diagnóstico ERR-01..08

Aplicabilidad: **API nueva**, endpoints de transporte local descritos en
[contrato-local.md](contrato-local.md). No son endpoints de DocuArchi.Api.
Consumidor único: asistente.html nativo. Mantener contrato JSON explícito y
respuestas no 2xx procesables por la UI, incluido Production sin stack trace.

Usar envelope con success/message/data/errors/meta; errores Code/UserMessage,
meta.RequestId y Metadata.Stage/Operation/TechnicalCode/TechnicalDetail cuando
conocidos. No rellenar causa desconocida con el mismo error genérico. Conservar
causa primaria y fallos de cierre/exportación separados en memoria. Sanitizar
antes de truncar, también en logs; nunca ex.Message crudo, SQL, tokens, secretos,
rutas absolutas o contenido documental. Mostrar diagnóstico seguro en Network
y UI con requestId; stdout no es el único canal.

Registrar en arquitectura exactamente ERR-01..08 con evidencia HTTP serializada,
correlación, sanitización, causa conocida/desconocida y resultado fallido sin
excepción; comprobar limpieza/rollback secundario si existe. ERR-07 puede ser
no aplicable como compatibilidad histórica de una API nueva, pero probar el
contrato de su consumidor. La plantilla de revisión queda pendiente hasta
implementar y ejecutar pruebas; OpenSpec válido no significa APIs aprobadas.

### D-09 Pruebas y documentación propia

Escribir funciones PowerShell con nombres descriptivos y ayuda útil en español.
No se planifica C# productivo; LEG-01..08 es no aplicable a esos métodos
inexistentes, sin renombrar históricos. Si aparece un helper C#, justificarlo,
aplicar nombres/XML por miembro y revisión semántica con hashes; transportar
la norma explícitamente si cambia el alcance hacia repos hermanos.

Pruebas PowerShell sin instalar módulos al operador; navegador con herramientas
de desarrollo ya disponibles o QA reproducible documentado. MySQL en contenedor
aislado provisionado externamente por el harness de pruebas, nunca por el
servidor local. Cuenta SELECT para lecturas y cuenta separada del DBA de prueba
para ejecutar los archivos generados. Probar estados y permisos reales del
esquema sintético, sin afirmar equivalencia con producción. MySQL 5.1 requiere
su propia ejecución; PASS en 5.7 no lo certifica. Inventariar motor/runtime y
proveedor realmente ensayados, y bloquear paquetes para combinaciones no aprobadas.

Documentación nueva en carpeta SCRUM propia; enlazar manual general, exploración
administrativa, SCRUM previos y prototipo sin acumular el cambio en SCRUM-453.
Documentar contratos locales, funciones PowerShell/JS, casos, cuatro diagramas
canónicos, despliegue y reversión. Revisión documental local con hashes y alcance
explícito; para este tooling no fingir inventario Roslyn sobre PowerShell/JS ni
declarar DOC-01..08 completo por un chequeo de enlaces. No añadir jobs a CI.

## Risks / Trade-offs

- Proveedor antiguo compatible con servidor legacy → aprobación explícita,
  doctor y matriz real; no degradación silenciosa ni selección por «primer DLL».
- Permisos compartidos y revocaciones → diff/impacto, confirmación por fingerprint,
  auditoría y relación usuario/perfil; cuenta SELECT no concede cambios reales.
- HTTP local accesible por otra página → origen/Host/sesión/CSRF, loopback y pruebas
  negativas; no prometer protección frente a malware del mismo usuario Windows.
- Snapshot viejo o cambio concurrente del DBA → relectura al exportar,
  precondiciones SQL, ventana operativa y revalidación posterior; no locks largos.
- Ruta existente en SQL sin pantalla → reportar condición no comprobada, sin
  estado «funcional E2E». gd.manager.configuracion permanece independiente.
- Tooling con archivos privados → salida fuera de Git, rutas confinadas,
  codificación de HTML y registros sanitizados; ningún SQL en logs.

## Migration Plan

1. Asignar SCRUM real si existe y vincular carpeta documental propia.
2. Implementar doctor/servidor y lecturas con proveedor aprobado, sin tocar BD.
3. Implementar planner, generador, HTML y reporte según contratos y escenarios.
4. Ejecutar pruebas aisladas de lectura, HTTP, UI y aplicación manual del SQL;
   completar ERR y revisión documental con evidencia vigente.
5. Entregar herramienta y configuración ejemplo, provisionar credenciales SELECT
   fuera de Git y confirmar el primer plan con el operador/DBA.
6. Retirar la herramienta cerrando el proceso y su sesión. Los cambios que el
   DBA haya aplicado se revierten con su evidencia previa y SQL revisado; no
   ejecutar una reversión automática desde el asistente.

## Open Questions

Solo datos de despliegue: SCRUM real, perfiles de conexión aprobados, proveedor
comprobado para el servidor objetivo e IDs reservados. Ninguna ausencia de esos
datos habilita exportación aplicable o acceso a una base no aprobada.
