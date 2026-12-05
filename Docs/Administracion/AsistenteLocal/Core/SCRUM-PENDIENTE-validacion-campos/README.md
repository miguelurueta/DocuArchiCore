# Validación de campos del asistente

Cambio `asistente-local-validacion-campos`; SCRUM pendiente. Antecedentes: [plantillas portables](../SCRUM-PENDIENTE-plantillas-portables-rbac/README.md) y [recuperación de sesión](../SCRUM-PENDIENTE-recuperacion-sesion-local/README.md). Cada cambio conserva su evidencia histórica; este directorio registra exclusivamente la validación frontend.

La grabación revisada muestra motivo vacío al preparar propuesta. El servidor rechazaba correctamente el texto, pero la UI mostraba «Revise los campos de la solicitud» sin identificar el dato faltante. Los botones no ejecutan submit de un formulario; los atributos min/max/maxlength no reemplazan una comprobación explícita.

La UI ahora comprueba campos por acción, muestra una explicación debajo del primer campo inválido, lo marca mediante aria-invalid/aria-describedby, abre su sección si estaba cerrada y lo enfoca después de habilitar controles. Al editar ese campo se retira su marca. La comprobación del servidor permanece vigente: existencia del responsable, reservas reales, relaciones y esquema se verifican allí.

## Reglas visibles

| Acción/campo | Regla local | Qué sucede si falla |
|---|---|---|
| Preparar / responsable | Entero 1..2147483647 | Señala ID del responsable; no envía plan |
| Preparar / motivo | Obligatorio, trim, máximo 250, una línea sin controles | Señala Motivo; no envía plan |
| Preparar / reservas | Ambas vacías permiten borrador; con algún dato exige ID y referencia | Señala dato faltante; no envía plan |
| Reserva / ID | Entero positivo y distinto de otros IDs capturados | Señala ID concreto |
| Reserva / referencia | Obligatoria si se captura ID, máximo 200 y sin controles | Señala referencia concreta |
| Asignación opcional local | Solo cuando activada: perfil declarado y destinatario entero positivo | Señala campo; desactivada no exige destinatario |
| Buscar responsable/destinatario | Login no vacío, máximo 120, sin controles | No envía consulta vacía; no expone login en mensaje |
| Agregar menú | Nombre, código ADM-, padre ADM-, permiso ADM_, ruta de pantalla y orden 0..9999 | Señala campo antes de modificar JSON |
| Agregar contenedor | Ruta omitida y control deshabilitado | No exige ruta de pantalla |
| Agregar perfil | Código válido; nombre requerido solo al definir | Requerir omite nombre y deshabilita su control |
| Capacidades reservadas | ADM_RBAC_* y ADMIN_SEGURIDAD_RBAC no se construyen aquí | Explica reserva para administración de seguridad |

Los campos de login permiten buscar el ID; no son obligatorios al preparar si ya se ingresó un ID válido. Reservas ausentes no son un error de formulario: permiten revisar borrador, cuyo SQL aplicable sigue bloqueado por el servidor. Texto se valida según el contrato PS actual: no se habilitan saltos de línea en motivo. No se atribuye a un campo específico un rechazo HTTP genérico que la UI no pueda conocer.

## Alcance y evidencia

Únicas fuentes de uso normal modificadas: `Tools/administracion-local/plantillas.js` (interacción) y `asistente.html` (estilos). Sin cambio de endpoint, DTO/envelope, mensajes HTTP, validadores PS, base real, C#, API principal, CI o APIs BE-04. ERR-01..08 y LEG C# no aplican a este cambio frontend; su declaración justificada está en [architecture-review.json](../../../../../openspec/changes/asistente-local-validacion-campos/architecture-review.json).

Pruebas: `node Tools/administracion-local/tests/validacion-campos.mjs` y regresión `node Tools/administracion-local/tests/recuperacion-sesion.mjs`. La primera usa Chromium y sesión/validación reales, pero intercepta conexiones/lecturas/envío del plan **solo en navegador**. Verifica que entradas inválidas no envían plan y que entradas válidas mantienen payload; no certifica un plan DB ni ejecuta SQL. La segunda verifica recarga, sesiones y CSRF reales sin DB.

Resultados y hashes se registran en `evidencias/aceptacion-campos.json`, `evidencias/regresion-recarga.json` y `evidencias/revision-local.json`. Capturas sintéticas sin datos reales; no se versionan grabación ni fotogramas del operador. [Inventario](01-Inventario.md), [diagramas](02-Diagramas.md). Revisión DOC manual incremental PS/JS, sin afirmar certificación Roslyn/DOC v1 ni cobertura total del repositorio.
