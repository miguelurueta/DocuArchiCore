# DocuArchi Platform - Exploracion de Migracion a Microservicios

Fecha: 2026-07-22

## Decision Arquitectonica

La migracion a microservicios es viable como direccion estrategica, pero no debe ejecutarse ahora como una separacion fisica completa de proyectos, bases de datos y despliegues. El estado actual de DocuArchi.Api corresponde a un monolito modular con acoplamientos compartidos en inyeccion de dependencias, sesion, permisos, repositorios, stored procedures y datos transaccionales.

La recomendacion es aplicar desde ahora una fase de preparacion: definir limites de negocio, contratos, rutas canonicas, ownership de datos, observabilidad, eventos y reglas de dependencia. La extraccion fisica debe hacerse gradualmente, cuando cada capacidad tenga contratos y datos suficientemente aislados.

Esta decision permite continuar los SCRUM funcionales sin bloquear el avance, pero obliga a que cada nueva implementacion quede clasificada por capacidad futura y no aumente acoplamientos entre dominios.

## Principio Rector

No partir por controllers. Partir por capacidades de negocio.

Mover controllers a proyectos separados sin separar datos, contratos, transacciones y dependencias crearia un monolito distribuido. El objetivo real es llegar a servicios con responsabilidad clara, contratos estables y ownership de datos.

## Estructura Objetivo

```text
DocuArchi.Platform
|-- gateway
|   `-- DocuArchi.ApiGateway
|
|-- services
|   |-- identity-service
|   |   |-- DocuArchi.Identity.Api
|   |   |-- DocuArchi.Identity.Application
|   |   |-- DocuArchi.Identity.Domain
|   |   `-- DocuArchi.Identity.Infrastructure
|   |
|   |-- menu-service
|   |   |-- DocuArchi.Menu.Api
|   |   |-- DocuArchi.Menu.Application
|   |   `-- DocuArchi.Menu.Infrastructure
|   |
|   |-- radicacion-service
|   |   |-- DocuArchi.Radicacion.Api
|   |   |-- DocuArchi.Radicacion.Application
|   |   |-- DocuArchi.Radicacion.Domain
|   |   `-- DocuArchi.Radicacion.Infrastructure
|   |
|   |-- workflow-service
|   |   |-- DocuArchi.Workflow.Api
|   |   |-- DocuArchi.Workflow.Application
|   |   |-- DocuArchi.Workflow.Domain
|   |   `-- DocuArchi.Workflow.Infrastructure
|   |
|   |-- document-service
|   |   |-- DocuArchi.Documentos.Api
|   |   |-- DocuArchi.Documentos.Application
|   |   |-- DocuArchi.Documentos.Domain
|   |   `-- DocuArchi.Documentos.Infrastructure
|   |
|   |-- editor-service
|   |   |-- DocuArchi.Editor.Api
|   |   |-- DocuArchi.Editor.Application
|   |   `-- DocuArchi.Editor.Infrastructure
|   |
|   |-- correspondencia-service
|   |   |-- DocuArchi.Correspondencia.Api
|   |   |-- DocuArchi.Correspondencia.Application
|   |   `-- DocuArchi.Correspondencia.Infrastructure
|   |
|   |-- ui-metadata-service
|   |   |-- DocuArchi.UiMetadata.Api
|   |   |-- DocuArchi.UiMetadata.Application
|   |   `-- DocuArchi.UiMetadata.Infrastructure
|   |
|   `-- document-processing-service
|       |-- DocuArchi.DocumentProcessing.Api
|       |-- DocuArchi.DocumentProcessing.Worker
|       `-- DocuArchi.DocumentProcessing.Infrastructure
|
|-- shared
|   |-- DocuArchi.Contracts
|   |-- DocuArchi.Security
|   |-- DocuArchi.Observability
|   `-- DocuArchi.Messaging
|
`-- deploy
    |-- docker-compose.yml
    |-- k8s
    `-- gateway-routes
```

## Mapa de Capacidades

| Microservicio futuro | APIs actuales candidatas | Responsabilidad |
| --- | --- | --- |
| identity-service | `api/account/*`, `api/accout/*`, `api/seguridad/*` | Login, JWT, OTP, recuperacion de password, claims, permisos base. |
| menu-service | `api/Menu/inicioMenu` | Menu dinamico, navegacion y permisos de modulos. |
| radicacion-service | `api/radicacion/*`, `api/PlantillaRadicado/*`, `api/tramite/*`, `api/configuracionPlantilla/*` | Registro de radicados, plantillas, campos dinamicos, validacion, pendientes, rotulos. |
| workflow-service | `api/workflow/*`, `api/workflowInboxgestion/*` | Rutas de trabajo, bandeja, tareas y usuarios workflow. |
| document-service | `api/gestor-documental/almacenamiento/*`, documentos, visor PDF, reemplazo PDF, eliminacion | Almacenamiento, consulta, visualizacion, reemplazo y permisos documentales. |
| editor-service | `api/gestor-documental/editor/*` | Editor documental, imagenes, plantillas y guardado. |
| correspondencia-service | `api/gestion-correspondencia/*`, `api/GestionCorrespondencia/*` | Respuestas, firmas, adjuntos y contexto historico. |
| ui-metadata-service | `api/ui/dynamic-table/*`, `/api/{modulo}/ui/table/*` | Tablas dinamicas, metadata UI y acciones genericas. |
| document-processing-service | `api/document-processing/jobs/*` | Procesamiento asincrono, OCR, extraccion, indexacion y jobs pesados. |

## Gateway

El frontend no debe hablar directamente con cada microservicio cuando estos existan. La entrada debe pasar por un gateway.

Rutas canonicas objetivo:

```text
/api/identity/*
/api/menu/*
/api/radicacion/*
/api/workflow/*
/api/documentos/*
/api/editor/*
/api/correspondencia/*
/api/ui-metadata/*
/api/document-processing/*
```

Responsabilidades del gateway:

- Autenticacion central.
- Rate limiting.
- CORS.
- Versionado.
- Correlation id y trazabilidad.
- Compatibilidad temporal con rutas legacy.
- Routing hacia servicios internos o hacia el monolito durante la migracion.

## Comunicacion Entre Servicios

Para consultas inmediatas:

- REST interno o gRPC, segun criticidad y necesidad de contrato fuerte.

Para procesos desacoplados:

- Eventos de dominio publicados por outbox.

Eventos candidatos:

- `RadicadoRegistrado`
- `DocumentoCargado`
- `DocumentoReemplazado`
- `TareaWorkflowCreada`
- `RespuestaGenerada`
- `OtpValidado`
- `IndexacionHistoricaSolicitada`

## Flujo Objetivo de Radicacion

```text
Frontend -> Gateway: POST /api/radicacion/registrar-entrante
Gateway -> Radicacion Service: registrar radicado
Radicacion Service -> Radicacion Service: validar plantilla y campos dinamicos
Radicacion Service -> Workflow Service: crear tarea workflow inicial
Radicacion Service -> Event Bus: publicar RadicadoRegistrado
Radicacion Service -> Gateway: consecutivo + IdEstadoRadicado
Gateway -> Frontend: resultado

Frontend -> Gateway: upload documento
Gateway -> Document Service: almacenar documento
Document Service -> Event Bus: publicar DocumentoCargado
Workflow Service -> Event Bus: consumir evento si afecta tarea
```

## Plan de Migracion Recomendado

### Fase 0 - Preparacion obligatoria

- Definir capacidades oficiales y rutas canonicas.
- Crear matriz de ownership de tablas, stored procedures, repositorios y endpoints.
- Identificar transacciones que cruzan radicacion, workflow, documentos y correspondencia.
- Definir contrato de usuario actual, claims, alias de base de datos y tenant/empresa.
- Definir event envelope comun: id, tipo, version, fecha, correlation id, causation id, usuario y payload.
- Introducir correlation id en logs y respuestas.
- Documentar reglas de dependencia entre capacidades.

### Fase 1 - Gateway delante del monolito

- Publicar rutas canonicas nuevas.
- Mantener rutas legacy por compatibilidad.
- Enrutar inicialmente todo al monolito.
- Centralizar CORS, autenticacion, trazabilidad y versionado.

### Fase 2 - Candidatos tempranos

`document-processing-service` es candidato temprano porque su naturaleza es asincrona, tiene jobs/workers y puede aislarse sin partir primero las transacciones principales.

`identity-service` debe endurecer primero contratos de token, claims y permisos. Su extraccion fisica es viable solo cuando la sesion actual y los permisos no dependan de accesos implicitos a datos compartidos.

### Fase 3 - Documentos

Extraer `document-service` cuando esten claros:

- Contratos de almacenamiento.
- Politicas de permiso documental.
- Reemplazo y eliminacion.
- Eventos documentales.
- Dependencias con radicacion, workflow y correspondencia.

### Fase 4 - Radicacion y Workflow

No separar fisicamente `radicacion-service` y `workflow-service` hasta definir la coreografia transaccional:

- Registro de radicado.
- Creacion de tarea workflow.
- Validaciones de plantilla/campos dinamicos.
- Pendientes y rotulos.
- Compensaciones y reintentos.

### Fase 5 - Correspondencia, Editor y UI Metadata

Extraer despues de estabilizar documentos y workflow. `ui-metadata-service` debe evitar convertirse en una fachada generica sobre toda la base de datos.

## Reglas Desde Ahora Para Nuevos SCRUM

Cada cambio funcional debe declarar:

- Capacidad dueña.
- Endpoints legacy y ruta canonica futura.
- DTOs/contratos afectados.
- Tablas, vistas, stored procedures y repositorios tocados.
- Dependencias cruzadas introducidas o reducidas.
- Eventos candidatos si el cambio representa un hecho de negocio.
- Pruebas focales y pruebas E2E reales cuando aplique.

Reglas de implementacion:

- No introducir nuevas dependencias directas entre dominios si puede resolverse por contrato.
- No compartir modelos de dominio entre capacidades.
- Mantener DTOs compartidos solo en contratos.
- Mantener seguridad, observabilidad y mensajeria como librerias transversales; no poner logica de negocio en `shared`.
- Preferir interfaces internas por capacidad antes de llamadas directas a repositorios de otro dominio.
- Cuando se agregue una validacion reusable, ubicarla en la capacidad dueña.

## Aplicacion a Trabajo Reciente

SCRUM-334, API de edicion de terceros de plantilla radicado, pertenece a la capacidad futura `radicacion-service`. La implementacion puede permanecer en el monolito actual, pero debe quedar clasificada como parte de radicacion.

La decision de reutilizar validaciones de registrar tercero es correcta para el modelo futuro: la validacion de terceros no debe duplicarse por endpoint, debe pertenecer al dominio/capacidad de radicacion y exponerse como pipeline reusable.

No se recomienda reabrir ni migrar fisicamente SCRUM-334 ahora. Debe migrarse despues junto con el conjunto coherente de `PlantillaRadicado`, plantillas, campos dinamicos y validaciones de radicacion.

## Riesgos Principales

- Separar controllers sin separar datos.
- Mantener transacciones distribuidas implicitas.
- Compartir repositorios entre servicios.
- Convertir `shared` en un contenedor de logica de negocio.
- Extraer identity sin contrato estable de claims, permisos, sesion y alias.
- Extraer workflow/radicacion sin saga, outbox o estrategia de compensacion.
- Crear `ui-metadata-service` como acceso generico a tablas de todos los dominios.

## Criterio de Extraccion Fisica

Una capacidad esta lista para extraerse cuando cumple:

- Tiene endpoints y contratos estables.
- Tiene ownership claro de datos.
- No requiere transacciones locales con otra capacidad para completar el caso principal.
- Sus dependencias externas estan expresadas por contratos o eventos.
- Tiene pruebas E2E y pruebas de contrato.
- Tiene observabilidad suficiente para operar fuera del monolito.
- Tiene estrategia de compatibilidad para rutas legacy.

## Conclusion

La migracion a microservicios debe iniciar ahora como arquitectura de preparacion y reglas de evolucion, no como separacion fisica inmediata. El monolito modular debe usarse como plataforma de transicion: cada nuevo SCRUM debe acercar el sistema a limites claros, contratos estables y menor acoplamiento.

La extraccion real debe hacerse por capacidades de negocio, empezando por gateway y componentes mas aislables, evitando una division artificial por carpetas o controllers.
