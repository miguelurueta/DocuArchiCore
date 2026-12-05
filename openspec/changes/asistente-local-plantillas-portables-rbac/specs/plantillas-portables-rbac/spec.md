## Purpose

Permitir que el operador prepare y transporte configuración administrativa reutilizable sin vincularla a usuarios, identificadores o snapshots de una instalación de origen.

## ADDED Requirements

### Requirement: RQ-01 Autoría independiente de identidades
El asistente SHALL permitir definir y descargar configuración de un menú personalizado o del menú OCR de almacenamiento, sus permisos, perfiles opcionales y sus relaciones, sin exigir responsable ni destinatario en la base de origen. Los recorridos locales provisionales MUST poder reorganizarse alrededor de la construcción de menús y las restricciones de asignación de RQ-07, conservando los casos de comportamiento y seguridad pertinentes.

#### Scenario: Definir sin usuarios
- **WHEN** el operador completa la definición de menú, permisos y perfil sin elegir actores
- **THEN** puede validar y descargar una plantilla, sin crear un plan SQL ligado al origen

#### Scenario: Elegir una dependencia existente
- **WHEN** el operador referencia un perfil o permiso existente
- **THEN** la plantilla declara su código y condición de dependencia, sin copiar miembros, auditoría ni permisos históricos del origen

### Requirement: RQ-02 Formato portátil cerrado y acotado
La plantilla SHALL tener versión y definición declarativa mediante ValueNode/codigo, con referencias lógicas y ordenamientos explícitos. El sistema MUST rechazar campos desconocidos, claves duplicadas, tipos incorrectos, referencias huérfanas, ciclos, versiones no soportadas y documentos que excedan 64 KiB, profundidad 12 o los límites operativos de 100 menús, 100 permisos, 20 perfiles y 200 relaciones menú-permiso. El formato MUST excluir usuarios/logins, IDs de origen, reservas, conexiones, snapshots, SQL, credenciales y campos de auditoría.

#### Scenario: Intentar transportar IDs de origen
- **WHEN** el documento contiene usuarioGestionId, IdMenuPrincipal, connectionId o un campo no permitido
- **THEN** se rechaza antes de consultar una base o generar archivos SQL

#### Scenario: Documento ambiguo o demasiado grande
- **WHEN** el JSON repite una clave incluso variando mayúsculas, contiene un ciclo o excede límites
- **THEN** se rechaza con un error funcional de formato, sin aceptar parcialmente su contenido

#### Scenario: Versión futura
- **WHEN** se importa una versión de plantilla diferente de la soportada
- **THEN** se explica que esa versión no es compatible, sin reinterpretarla como versión 1

### Requirement: RQ-03 Definición reproducible
El sistema SHALL normalizar la plantilla y devolver un hash de definición estable ante cambios irrelevantes de orden de claves/colecciones. MUST preservar los valores válidos y materializar el orden y metadatos especiales del preset OCR, sin reinterpretarlos al importarlos. El hash MUST presentarse como trazabilidad y no como firma o autorización.

#### Scenario: Cambiar solo orden del JSON
- **WHEN** dos documentos válidos contienen la misma definición con claves o colecciones en diferente orden
- **THEN** producen igual definición normalizada y hash

#### Scenario: Transportar el preset OCR
- **WHEN** se exporta e importa el preset
- **THEN** la definición conserva tooltip, tarjeta y órdenes declarados, incluidos PDOC 10, Histórico 20 y Terceros 30

### Requirement: RQ-04 Importación explicada y segura
La UI SHALL permitir escoger el archivo, revisar su configuración y decidir descargarlo o preparar un destino. MUST explicar qué información viaja y qué actores se seleccionan después; MUST mostrar texto importado sin ejecutarlo y mantener navegación por teclado y ancho de 320 px. El servidor MUST validar el contenido sin admitir rutas arbitrarias de archivo, DSN o SQL.

#### Scenario: Archivo con texto parecido a HTML
- **WHEN** un nombre válido contiene texto que podría interpretarse como marcado
- **THEN** la revisión lo muestra como texto y no ejecuta código

#### Scenario: Descargar para otro operador
- **WHEN** se descarga una definición validada
- **THEN** el archivo contiene solo la configuración permitida y puede importarse sin acceso a la base de origen

### Requirement: RQ-05 Validación HTTP local
POST /local/plantillas/validaciones SHALL aceptar únicamente el envoltorio definido de plantilla y devolver la definición normalizada, hash y advertencias con HTTP 200 y el contrato diagnóstico del asistente. MUST requerir sesión, CSRF, Host y Origin válidos, no consultar la base y mantener los límites del cuerpo HTTP.

#### Scenario: Validación sin base disponible
- **WHEN** existe sesión válida, la plantilla es correcta y ninguna base está disponible
- **THEN** la validación y exportación declarativa funcionan sin consultar una conexión

#### Scenario: Solicitud sin autorización local
- **WHEN** falta sesión o CSRF, o el origen no es válido
- **THEN** se rechaza antes de procesar el documento con el contrato de seguridad vigente

### Requirement: RQ-15 Catálogo por colecciones y navegación independiente
El motor SHALL preparar colecciones de menús, permisos y cero o varios perfiles usando el mismo contrato y sin ramas de negocio por módulo. MUST permitir preparar navegación sin perfiles ni destinatario y exportar el catálogo sin una conexión disponible.

#### Scenario: Agregar otra opción sin modificar el motor
- **WHEN** un catálogo válido incorpora nodos y relaciones adicionales dentro de los límites
- **THEN** el motor los valida y prepara por datos sin un recorrido C# o PowerShell especial

#### Scenario: Solo navegación
- **WHEN** perfiles está vacío y asignacion es null
- **THEN** no se generan registros de adm_perfil, adm_perfil_permiso ni adm_usuario_perfil
