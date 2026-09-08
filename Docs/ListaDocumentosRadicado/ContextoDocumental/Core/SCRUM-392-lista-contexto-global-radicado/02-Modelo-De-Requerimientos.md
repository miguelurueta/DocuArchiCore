# Modelo de requerimientos

## Objetivo funcional y actores

El usuario autenticado de Consulta debe listar los documentos de un radicado sin conocer previamente el gabinete ni el campo de relación. Actores: frontend, API, servicio de contexto, servicio de listado y MySQL.

## Precondiciones y postcondiciones

- JWT válido con `usuarioid`, `defaulalias` y, para Workflow, `defaulaliaswf`.
- El radicado y su configuración documental existen sin ambigüedad.
- Al finalizar, el frontend recibe contexto canónico y una lista paginada de documentos; no se modifica información.

## Reglas de negocio

- `resolutionSource` es `RADICACION` o `WORKFLOW`; no existe fallback automático.
- `sourceModule=CONSULTA`, `codigoImpl=consulta` y `documentRelationScope=documentsOnly`.
- El campo de radicado debe pertenecer al catálogo cerrado central.
- Workflow exige ruta y tarea y valida coincidencia del radicado.
- CONSULTA nunca concede eliminación.

## Casos de uso y flujos alternos

1. Resolver contexto desde Radicación y consultar documentos.
2. Resolver contexto desde Workflow y consultar documentos.
3. Rechazar fuente inválida (400), inexistencia (404), ambigüedad/mismatch (409), configuración inválida (500) o ausencia de autenticación (401).

## Criterios de aceptación

- Contexto: HTTP 200 y contrato canónico.
- Aprobación E2E final: listado HTTP 200, `success=true`, `Rows.length > 0` y `Pagination.Total > 0` sobre datos reales.
- No se registran tokens, contraseñas, cadenas ni contenido documental.

## Dependencias, restricciones y fuera de alcance

Depende del esquema existente y del endpoint de listado. No crea tablas, no elimina documentos, no descarga binarios y no selecciona automáticamente una fuente de resolución.
