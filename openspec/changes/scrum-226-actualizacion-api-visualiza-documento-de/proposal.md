## Why

`POST /api/gestor-documental/documentos/visualizacion/resolve` resuelve el archivo fisico de un documento a partir de metadata legacy (`DISC`, `IDEX`, `PAG`) y una ruta de almacenamiento del gabinete. Hoy el flujo depende de una sola ruta activa de `system1rut`; si esa ruta no tiene la carpeta o el archivo esperado, la API termina con un error poco accionable aunque existan rutas alternativas configuradas para el mismo gabinete.

El cambio SCRUM-226 busca cerrar esa brecha sin romper el contrato actual del frontend: misma ruta HTTP, mismos `AppResponses<T>`, mismo token temporal de descarga, mismas claims (`defaulalias`, `usuarioid`) y mismo comportamiento TIF/PDF.

## What Changes

- Agregar resolucion multiruta para visualizacion documental usando rutas activas de `system1rut`.
- Consultar rutas con `DapperCrudEngine` + `QueryOptions`, filtrando `gabinete`, `tipo_rut = 1`, `est_rut = 1` y ordenando por `orden_rut ASC`, `IDRUT ASC`.
- Mantener `GetRouteAsync` para compatibilidad y agregar `GetRoutesAsync` para el flujo multiplex.
- Evaluar rutas de forma ordenada, deduplicar rutas repetidas, validar ruta/carpeta/archivo y detenerse en el primer archivo valido.
- Normalizar errores para separar diagnostico tecnico backend en `message` y mensaje amigable/accionable en `errors[].Message`.
- Preservar `meta.status`, semantica de toast frontend, endpoint `download/{token}` y conversion TIF a PDF.
- Agregar observabilidad estructurada por intento de ruta sin exponer rutas fisicas en responses.
- Cubrir el cambio con pruebas de repository, service, controller y regresion de token/TIF/PDF cuando aplique.

## Non-Goals

- No cambiar el endpoint publico `resolve`.
- No cambiar el endpoint publico `download/{token}`.
- No introducir SQL manual, `QueryAsync`/`ExecuteAsync` directo ni interpolacion SQL.
- No exponer paths fisicos, canonical paths ni stacktraces en responses.
- No cambiar el contrato DTO publico salvo que sea estrictamente necesario para mapear campos existentes de `system1rut`.
- No modificar reglas funcionales de almacenamiento, reemplazo PDF o eliminacion documental fuera del impacto compartido del repository de rutas.
- No implementar cambios frontend; solo preservar compatibilidad con la semantica actual de toasts.

## Capabilities

### Modified Capabilities

- `jira-scrum-226`: Visualizacion documental con resolucion multiruta, fallback ordenado, validacion runtime, mensajes UX-friendly y trazabilidad segura.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-226
- OpenSpec change path: `openspec/changes/scrum-226-actualizacion-api-visualiza-documento-de/`
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`
- Runtime code expected:
  - `DocuArchi.Api/Controllers/GestorDocumental/Documentos/VisualizacionDocumentoController.cs`
  - `MiApp.Services/Service/GestorDocumental/Documentos/VisualizacionDocumento/IVisualizacionDocumentoService.cs`
  - `MiApp.Repository/Repositorio/GestorDocumental/AlmacenamientoDocumental/StorageRoute/StorageRouteRepository.cs`
  - `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Physical/StorageRouteModel.cs`
  - tests under `DocuArchiCore/tests/TramiteDiasVencimiento.Tests/`
