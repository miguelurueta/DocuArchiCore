# SCRUM-452 — Worker y extracción compartida

Estado: worker, despacho idempotente, lectura común y backfill implementados en ramas SCRUM-452. Hay 28 pruebas focales previas correctas en MySQL 5.1.37/HTTP Production; aceptación con proveedores reales y revisión final en curso. Esta carpeta es exclusiva de SCRUM-452.

Alta ejecutable: [Sql/01-up-mysql51.sql](Sql/01-up-mysql51.sql). Crea tres tablas ra_ compatibles con MySQL 5.1, sin procedimientos almacenados. El usuario confirmó su aplicación; [registro de confirmación](Evidencias/application-schema-confirmation.json). Las pruebas propias usan bases aisladas y no certifican el esquema de la base de aplicación.

Fuentes: [prompt fase 3](../../../../Architecture/ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/03-worker-extraccion-compartida.md), [contrato común](../../../../Architecture/ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/00-contrato-comun.md), [OpenSpec](../../../../../openspec/changes/scrum-452-03-ocr-almacenamiento-worker-y-extraccio/proposal.md) y [decisiones D-01..D-11](../../../../../openspec/changes/scrum-452-03-ocr-almacenamiento-worker-y-extraccio/refinement.md).

Prerrequisitos: [SCRUM-450](../SCRUM-450-politica-identidad-persistencia/README.md) y [SCRUM-451](../SCRUM-451-intencion-durable-confirmacion-fisica/README.md). Se conserva su documentación/evidencia histórica; esta carpeta registra únicamente la fase 3.

Se utiliza la estructura ampliada por la frontera HTTP existente de jobs. Los documentos 03/04/05/07/08 equivalen a cambios técnicos, funciones, contratos, pruebas y observabilidad de la estructura interna; no se duplica la numeración.

| Documento | Contenido |
|---|---|
| [01-Resumen](01-Resumen.md) | Alcance y estado real |
| [02-Modelo-De-Requerimientos](02-Modelo-De-Requerimientos.md) | Requisitos y decisiones |
| [03-Cambios-Tecnicos](03-Cambios-Tecnicos.md) | Implementacion por capa y transacciones |
| [04-Funciones](04-Funciones.md) | Funciones y contratos implementados |
| [05-Contratos-Api](05-Contratos-Api.md) | Frontera HTTP y compatibilidad |
| [06-Documento-Tecnico-Frontend](06-Documento-Tecnico-Frontend.md) | Límites del consumo |
| [07-Pruebas](07-Pruebas.md) | Evidencia ejecutada y aceptación pendiente |
| [08-Observabilidad](08-Observabilidad.md) | Correlación y datos permitidos |
| [09-Riesgos-Y-Compatibilidad](09-Riesgos-Y-Compatibilidad.md) | Dependencias, rollout y rollback |

La carpeta `Evidencias` contiene baseline de commits/ramas/cambios preexistentes, copia original del contexto Jira y tareas del generador. Es evidencia de exploración, no de ejecución OCR. No hay aprobación arquitectónica ni activación productiva de esta fase.

E2E real adicional: [3 escenarios HTTP con API externa y hosts autom?ticos, resultados y texto extra?do](Evidencias/E2E/README.md). Las 248 pruebas previas son integraci?n/contrato; el reporte adicional acredita el recorrido completo.

Publicacion parcial: [Models PR #139](https://github.com/miguelurueta/MiApp.Models/pull/139), coordinador #751 actualizado. CI remoto bloqueado; detalle en [Evidencias/publication-status.json](Evidencias/publication-status.json). Reconstruccion final local: build y Swagger PASS, dos avisos advisory y cero errores. Sin merge ni cambio de visibilidad.

Publicacion: cuatro satelites integrados con CI remoto aprobado; Core #751 espera la validacion final del manifiesto inmutable. La autorizacion incluye ventanas publicas temporales y restauracion a privado. Ver Evidencias/publication-status.json y publication-sdk-alignment.json.

Integracion verificada: Models #139, Repository #218, Services #329, API #256 y Core #751 mergeados con CI remoto aprobado. Core valido los siete commits del manifiesto (run 40798564633). Evidencias/publication-status.json registra runs, SHAs y merges; los fallos iniciales se conservan en publication-sdk-alignment.json y publication-base-refresh.json.
