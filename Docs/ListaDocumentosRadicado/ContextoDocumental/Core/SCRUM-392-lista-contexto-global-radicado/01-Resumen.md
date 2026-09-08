# SCRUM-392 — Resumen

SCRUM: SCRUM-392. Módulo: Gestor Documental / Contexto Documental.

Objetivo: resolver de forma canónica el gabinete y campo de un radicado de Radicación o Workflow y usar ese contexto para consultar su lista de documentos en modo `CONSULTA`.

Repos impactados: DocuArchi.Api, MiApp.DTOs, MiApp.Models, MiApp.Services, MiApp.Repository y DocuArchiCore.

Flujo funcional: autenticación → resolución explícita del contexto → consulta `ListaDocumentosRadicados/query` → lista paginada. CONSULTA es sólo lectura y no habilita eliminación.

Compatibilidad: MySQL legacy con tipos `1/2` y campos `RADICADO`, `ENLASE`, `NUMERORADICA` y `RECIBOCAJA`. Persistencia mediante DapperCrudEngine y QueryOptions.

Resultado: E2E local real aprobada con el radicado `2600466700062`, tres documentos y total tres. Véase [07-Pruebas-E2E-Real.md](07-Pruebas-E2E-Real.md).

Endpoint principal: `GET /api/gestor-documental/radicados/{radicado}/contexto-documental`.

## Ficha obligatoria del cambio

- Rutas de código modificadas: Controller y DI en API; DTOs; Models/catálogo; Service/resolvers/errors; Repository; integración de ListaDocumentosRadicados; runner E2E en Core.
- Contratos afectados: nuevo GET de contexto y reconocimiento aditivo de CONSULTA en el POST de listado.
- Funciones agregadas/modificadas: inventario con firmas y cobertura en [04-Funciones.md](04-Funciones.md).
- Servicios y repositorios: orquestador con dos resolvers; repository DapperCrud/QueryOptions; adaptación focal del listado.
- Modelos/DTOs: query y response camelCase; request/candidate/status internos; catálogo central.
- DI afectado: registros scoped dentro de `AddGestorDocumental`; sin dispersión en `Program.cs`.
- Validaciones: fuente exclusiva, parámetros por fuente, unicidad, mismatch, campo allowlist y CONSULTA read-only.
- Pruebas ejecutadas: build, 34 focales y E2E local real 1/1; detalles y comandos en [07-Pruebas.md](07-Pruebas.md).
- Pruebas no ejecutadas: carga/concurrencia, porque el cambio es un GET inicial sin escritura; la E2E real no se ejecuta en CI por requerir configuración local protegida.
- Riesgos residuales: configuración legacy, calidad de datos históricos y coordinación multi-repo; mitigaciones en [09-Riesgos-Y-Compatibilidad.md](09-Riesgos-Y-Compatibilidad.md).
