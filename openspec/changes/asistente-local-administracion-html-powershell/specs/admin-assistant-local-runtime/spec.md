## Purpose

Permitir usar el asistente desde un navegador servido localmente, con dependencias
comprobadas, acceso de operador delimitado y diagnóstico observable sin modificar
la base de datos ni los servicios de producto.

## ADDED Requirements

### Requirement: RQ-01 Inicio autónomo y dependencias explícitas
El asistente SHALL funcionar en Windows PowerShell 5.1 x64 con un proveedor MySQL
aprobado, sin requerir React, Node, compilación de aplicaciones ni instalación
automática de dependencias. SHALL comprobar runtime/proveedor antes de habilitar
lecturas y declarar solo las combinaciones realmente verificadas.

#### Scenario: Entorno disponible
- **WHEN** el operador inicia con runtime, proveedor y configuración compatibles
- **THEN** el asistente ofrece una dirección local y permite abrir las preguntas en el navegador.

#### Scenario: Proveedor incompatible o ausente
- **WHEN** el proveedor no puede cargarse o su combinación no está aprobada
- **THEN** el asistente explica la dependencia faltante y bloquea las lecturas sin descargar otro proveedor ni degradar TLS.

### Requirement: RQ-02 Sesión local y acceso desde el navegador
El asistente SHALL escuchar solo en loopback, aceptar únicamente Host/origen
propios y exigir una sesión local creada con secreto de arranque de un uso.
SHALL rechazar peticiones de datos sin sesión y POST sin protección CSRF.
Los secretos SHALL permanecer fuera de URLs query, reportes, logs y persistencia
del navegador. La sesión local SHALL NOT presentarse como login de producto.

#### Scenario: Arranque del operador
- **WHEN** el navegador consume el secreto de arranque válido dentro de su plazo
- **THEN** obtiene una sesión local, se retira el secreto de la dirección visible y puede consultar el asistente.

#### Scenario: Otro origen o sesión no autorizada
- **WHEN** una solicitud usa otro Host/origen, un secreto reutilizado o carece de sesión/CSRF requeridos
- **THEN** se rechaza sin lecturas de datos ni generación de archivos.

### Requirement: RQ-03 Frontera de lectura y ausencia de ejecución SQL
El servidor local SHALL utilizar una cuenta SELECT por defecto y operaciones de consulta
cerradas con valores parametrizados. Por instrucción expresa del usuario, SHALL admitir
root únicamente en loopback mediante opt-in en configuración local y referencia de
autorización. SHALL distinguir permisos reales de la cuenta y consultas limitadas
a lectura, sin declarar root como cuenta SELECT. SHALL NOT aceptar SQL, DSN, tablas, alias
arbitrarios ni scripts del navegador. SHALL NOT ejecutar DDL, DML, seeds,
ensayos, reparaciones o paquetes generados en la base.

#### Scenario: Solicitud de consulta autorizada
- **WHEN** se consulta una operación conocida con parámetros válidos
- **THEN** se ejecuta únicamente su lectura predefinida sobre la conexión aprobada.

#### Scenario: Intento de ejecutar o inyectar SQL
- **WHEN** el cliente envía una sentencia, una operación desconocida o solicita aplicar un paquete
- **THEN** la solicitud se rechaza y las filas/esquema conservan su estado.

#### Scenario: Root local autorizado expresamente
- **WHEN** la conexión local declara allowPrivilegedLocalAccount y una referencia de autorización expresa
- **THEN** root puede consultar el catálogo cerrado; metadata informa readOnly false y queryOnly true, y sin esa autorización la misma cuenta se rechaza.

### Requirement: RQ-04 Errores locales observables y sanitizados
Las respuestas HTTP nuevas SHALL cumplir ERR-01..08 con código público estable,
mensaje funcional y requestId; etapa, operación y causa técnica segura cuando
estén disponibles. SHALL conservar causa principal y fallos secundarios separados,
sanitizar antes de truncar y mostrar diagnóstico también en Production. Respuestas
de error y logs SHALL excluir credenciales, tokens, SQL, stack traces, rutas absolutas y
datos personales no requeridos. El consumidor SHALL procesar HTTP no exitosos.

#### Scenario: Dependencia falla con causa conocida
- **WHEN** una lectura falla por una dependencia diagnosticada
- **THEN** Network y la UI muestran código, mensaje, causa segura y el mismo requestId que los logs sanitizados.

#### Scenario: Causa desconocida o resultado fallido sin excepción
- **WHEN** la operación falla sin causa pública disponible o informa un resultado fallido sin lanzar excepción
- **THEN** retorna un error funcional correlacionado sin inventar detalle técnico ni convertir el fallo en éxito.

#### Scenario: Fallo primario y limpieza secundaria
- **WHEN** falla una operación y también falla su liberación o limpieza
- **THEN** el diagnóstico conserva el fallo primario, registra separadamente el secundario y no expone mensajes crudos del proveedor.

### Requirement: RQ-05 Límites, expiración y cierre
El asistente SHALL limitar JSON a 64 KiB, consultas a 15s, páginas de catálogo a
200 filas, paquetes a 10 MiB y sesión a 30 min de inactividad. SHALL liberar
listener, conexiones y secretos al cerrar, sin abrir puertos públicos ni modificar
firewall/URL ACL automáticamente. SHALL rechazar rutas de archivo no autorizadas.

#### Scenario: Petición excesiva o consulta vencida
- **WHEN** una solicitud supera el tamaño permitido o la lectura vence
- **THEN** recibe un error controlado, no un resultado parcial presentado como completo, y los recursos se liberan.

#### Scenario: Puerto no disponible o cierre
- **WHEN** no puede iniciarse el listener o el operador cierra el proceso
- **THEN** se informa la condición o se libera el servicio sin modificar el sistema para obtener privilegios.

### Requirement: RQ-24 Evidencia propia y límites de aceptación
La entrega SHALL incluir contratos locales, escenarios ejecutados, hashes y
matriz de runtime/proveedor/motor realmente probados, en documentación propia
identificada por su SCRUM cuando esté asignado. SHALL diferenciar evidencia
histórica y actual, pruebas aisladas y ambiente real. SHALL NOT declarar aprobación
runtime por OpenSpec válido, compilación o pruebas de otro SCRUM, ni añadir tareas
a CI por esta validación local.

#### Scenario: Cierre técnico del cambio
- **WHEN** se solicita aceptar la implementación
- **THEN** se dispone de evidencia actual de HTTP, SQL generado, UI y documentación, con pendientes explícitos y sin reutilizar reportes cuyo contenido cambió.

#### Scenario: Motor legacy no ejecutado
- **WHEN** se probó MySQL 5.7 pero no MySQL 5.1
- **THEN** la matriz informa esa limitación y no certifica ni habilita automáticamente una combinación no aprobada.

### Requirement: RQ-25 Independencia de compilación y publicación de la API
La herramienta SHALL iniciarse y distribuirse de manera independiente de la API
principal, sin agregarse a la solución productiva, sin ProjectReference ni DI y
sin requerir dotnet build/publish, DLL de bin/obj productivos o una API en ejecución.
Sus scripts, HTML, configuración, proveedor y reportes SHALL quedar fuera de
los elementos de compilación y archivos de salida/publicación de los proyectos
productivos, incluso ante globs automáticos del SDK Web.

#### Scenario: Compilación o publicación del producto
- **WHEN** se evalúa, compila o publica el proyecto principal con la herramienta presente en Tools
- **THEN** ningún archivo de la herramienta participa en compilación ni se copia a la salida o publicación del producto.

#### Scenario: Uso independiente
- **WHEN** el operador abre la herramienta con su runtime y proveedor aprobados, sin API iniciada ni bin/obj productivos
- **THEN** la interfaz y las lecturas autorizadas funcionan sin compilar o arrancar la API.
