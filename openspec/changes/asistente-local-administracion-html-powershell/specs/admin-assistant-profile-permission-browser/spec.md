## ADDED Requirements

### Requirement: RQ-36 No omitir selecciones sin preparar
Si existen casillas marcadas sin ejecutar su acción de lote, ambos accesos a revisión SHALL bloquearse con mensaje que indique cantidad y acción pendiente, antes de solicitar el plan HTTP. La cabecera SHALL mostrar el aviso y permitir preparar el lote explícitamente. SHALL NOT agregar, retirar o reactivar automáticamente; preparar/desmarcar/limpiar selección elimina el bloqueo. Los cambios ya preparados se conservan y la creación vacía sin selección sigue disponible.

#### Scenario: Selección marcada sin acción
- **WHEN** el operador marca permisos y pulsa Revisar propuesta o Preparar propuesta sin preparar el lote
- **THEN** permanece en edición, ve cantidad/acción faltante y no se solicita un plan ni se genera SQL

#### Scenario: Propuesta mixta y resolución explícita
- **WHEN** existe un cambio preparado y otra casilla seleccionada sin acción
- **THEN** revisión queda bloqueada sin perder el cambio anterior; preparar el lote o limpiar selección permite continuar con los cambios explícitos

### Requirement: RQ-32 Catálogo consultado por páginas
El asistente SHALL ofrecer POST /local/perfiles/catalogo con filtros de estado, búsqueda y módulo resueltos mediante SELECT parametrizado y LIMIT/OFFSET SQL, sin descargar el snapshot completo por cada página. SHALL conservar consultas/planes previos y sus contratos. SHALL devolver conteos globales por estado, módulos y total filtrado, con límite200 por página.

#### Scenario: Catálogo grande y búsqueda
- **WHEN** el operador busca o filtra permisos de un perfil
- **THEN** recibe solo la página solicitada, con conteos y módulos del catálogo administrable y estados de relación actual diferenciados del catálogo inactivo

### Requirement: RQ-33 Selección y acciones explícitas
La UI SHALL separar Asignados/Disponibles/Retirados/Cambios pendientes, permitir selección múltiple de la página y ejecutar quitar/agregar/reactivar según la vista. Seleccionar SHALL NOT cambiar la propuesta. SHALL mostrar100 cambios máximos y rechazar un lote completo si los supera, sin aplicar parcialmente. Deshacer SHALL restaurar el estado consultado.

#### Scenario: Preparar lote y deshacer
- **WHEN** el operador selecciona permisos, prepara su acción y deshace uno
- **THEN** conserva los demás cambios y elimina únicamente la acción deshecha; nada se escribe en DB

### Requirement: RQ-34 Continuidad visible y accesible
La UI SHALL conservar cambios entre búsquedas/módulos/páginas, mostrar resumen persistente con conteos por acción y estado sin aplicar, permitir revisar pendientes y confirmar descarte al cambiar perfil/destino/operación si existen cambios. SHALL funcionar con teclado y320px sin desbordamiento de página.

#### Scenario: Cambio de página y de perfil
- **WHEN** hay cambios pendientes y el usuario pagina o selecciona otro perfil
- **THEN** paginar conserva el borrador y cambiar de perfil exige aceptar o cancelar su descarte

### Requirement: RQ-35 Mismo ciclo de revisión y auditoría
Las acciones SHALL reutilizar plan/revisión/impacto/confirmaciones/SQL/verificación existentes, sin instalar auditoría, modificar permisos globales o asignar usuarios. Falta de auditoría SHALL seguir bloqueando paquetes con cambios de relación; creación vacía permanece disponible. Nueva frontera HTTP SHALL cumplir ERR-01..08 con evidencia local Production y conservar causa primaria/secundaria y privacidad.

#### Scenario: Propuesta sin aplicar
- **WHEN** se prepara un retiro desde la tabla
- **THEN** se revisa el impacto y genera SQL solo tras confirmar, sin escrituras HTTP ni afirmar revocación inmediata de JWT
