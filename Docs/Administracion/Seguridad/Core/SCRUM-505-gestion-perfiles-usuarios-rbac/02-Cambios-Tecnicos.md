# Cambios técnicos

## Responsabilidades y reutilización

| Repositorio | Cambio propio | Soporte conservado |
|---|---|---|
| MiApp.DTOs | Requests cerrados de creación/edición/estado; resultado de seis campos y revisión de impacto; filtros opcionales en consulta | Envelope AppResponses y proyecciones existentes |
| MiApp.Models | Estado relevante completo de perfiles/personas/membresías/concesiones/permisos y revisión interna; HuellaImpactoEsperada nullable | Contexto del servidor, comando y resultado durable |
| MiApp.Repository | Transiciones y snapshot del objetivo/vías alternativas; filtro exacto R06; inserción de recurso mediante motor existente | Unidad, registro de comandos, QueryOptions, errores del proveedor y evento atómico |
| MiApp.Services | Seis casos de uso, validación, revisión/cálculo de impacto y mapping público | Resolver de identidad/ámbito, guardas y fábrica de errores |
| DocuArchi.Api | Seis acciones delgadas y registros en AddAdministracion; pruebas focales/HTTP/MySQL | Autenticación, policies de las nueve capacidades, normalización de errores RBAC |

## Estado y concurrencia

Perfil creado vacío/inactivo, código canónico único e inmutable. R13 cambia solo nombre/descripción tras comparar ordinalmente los valores y estado esperados; null no equivale a vacío. Cambiar código, Activo, integrantes, permisos o actor mediante propiedades inyectadas se rechaza. Datos de autor/UTC se calculan en servidor.

R08 conserva los otros perfiles y exige tercero/persona/perfil activos y contenido delegable. Reactiva de forma explícita limpiando revocación. R09 conserva asignado_por/en y registra revocación; admite destinatario inactivo y ausencia como no-op sin fabricar filas. R14/R15 conservan relaciones; perfil protegido o propio del actor no se modifica. ADM_RBAC_* y códigos fuera de ADM_ no son delegables. Administrar no exige poseer personalmente todos los permisos de negocio.

## Dos huellas distintas

HuellaImpacto es SHA256 de JSON canónico versión 1: actor, empresa, módulo, alias, familia/operación/perfil/destinatario y snapshot relevante ordenado. Incluye estados, membresías/concesiones y autoría/fechas, con otras vías de concesión. Igual orden lógico produce igual huella; sustituir vínculos conservando cantidades cambia la huella. No se calcula desde filas paginadas ni desde permissions.length/users.length.

UsuariosAfectados cuenta personas activas cuyo conjunto deduplicado de permisos ADM_ efectivos cambia. RequiereNuevoLogin se recomienda para ese cambio efectivo, sin invalidar JWT previos. Un cambio de configuración puede afectar cero personas porque otra vía conserva sus permisos.

HuellaImpactoEsperada viaja en cuatro comandos. La huella durable de solicitud sigue identificando intención/actor/ámbito/cuerpo e incluye ese campo. Su null se omite del JSON para conservar huellas del soporte anterior. La huella de revisión no autoriza: el servidor reautoriza y recalcula bajo la unidad.

## Transacción y replay

El registro compartido toma exclusión y reautoriza antes de resolver la clave. Si ya existe con huella idéntica devuelve el resultado histórico sin callback, sin comparar un impacto consumido ni generar otro evento. Si es nueva, el callback valida recurso, guardas, estado/metadatos y huella antes de mutar; cambio y evento comparten transacción. Un no-op nuevo conserva fila/autoría y registra cambio falso. Un conflicto o fallo de auditoría revierte toda la unidad.

R02 con revisión acredita consulta y operación antes de revelar recurso y devuelve detalle, conteos e impacto del mismo snapshot autorizado. Sin parámetros nuevos conserva su consulta previa. R06 aplica PerfilCodigo a COUNT y filas; los demás filtros exclusivos de auditoría siguen rechazados. Fuente caída nunca se presenta como lista vacía.

## Diagnóstico y límites

Se conserva AppResponses, Code/UserMessage y RequestId actual, etapa/operación/código/detalle técnicos controlados en Production. No se copia ex.Message ni se publican claves, cuerpo, motivo, DSN o snapshot. Se distingue causa primaria, fallo secundario y commit no confirmado. Un GET fallido posterior no revierte un POST confirmado. [Contratos](05-Contratos-Api.md), [firmas y objetivos](04-Funciones.md) y [casos](02-Modelo-De-Requerimientos.md).
