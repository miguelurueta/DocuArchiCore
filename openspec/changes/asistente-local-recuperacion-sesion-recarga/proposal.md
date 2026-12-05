## Why

La grabación de la revisión muestra que recargar la página deja el asistente sin inicializar, porque el fragmento de arranque se elimina tras su primer uso y la UI exige recibirlo nuevamente. La sesión válida sigue en el servidor/cookie, pero no hay un recorrido para recuperarla ni obtener el token CSRF en memoria de la nueva página.

## What Changes

- Extender POST /local/session para recuperar exclusivamente una sesión vigente mediante cookie y Origin exacto.
- Mantener secreto inicial de un uso, vencimiento y protección CSRF para las operaciones de negocio.
- Aislar el nombre de cookie por puerto del asistente, evitando interferencia entre ventanas de distintas instancias.
- Esperar la inicialización de sesión antes de validar o descargar, en lugar de informar un error por una carrera de arranque.
- Probar recarga real en navegador y dos instancias, sin DB ni escritura de configuración/usuarios.

## Capabilities

### New Capabilities

- `asistente-local-recuperacion-sesion`: recuperación tras recarga, aislamiento entre instancias y conservación de la frontera de autenticación local.

### Modified Capabilities

Ninguna especificación publicada. Se extiende el asistente existente y se conserva su documentación previa como antecedente.

## Impact

- Repositorio: DocuArchiCore, Tools/administracion-local, OpenSpec y documentación propia.
- Sin cambios en DocuArchi.Api, C#, MySQL, APIs productivas BE-04 ni CI.
- Carpeta propia Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-recuperacion-sesion-local/; SCRUM pendiente, sin inventar Jira.
