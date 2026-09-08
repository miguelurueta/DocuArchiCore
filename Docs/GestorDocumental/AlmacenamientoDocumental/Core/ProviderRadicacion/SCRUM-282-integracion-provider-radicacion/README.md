# SCRUM-282 - Integracion del provider RADICACION

## SCRUM

SCRUM-282

## Modulo

GestorDocumental / AlmacenamientoDocumental / CabinetIndexProviders

## Objetivo

Integrar el punto de resolucion de Cabinet Index en el flujo real de almacenamiento para que RADICACION resuelva indices antes del orquestador transaccional.

## Repos impactados

| Repo | Impacto |
|---|---|
| MiApp.Services | `AlmacenarDocumentoUseCase` invoca `ICabinetIndexResolutionPoint` despues de construir `StorageContext` y antes del orquestador. |
| DocuArchiCore | Tests, OpenSpec y documentacion. |

## Fuera de alcance

- No se crean controllers.
- No se crean endpoints.
- No se cambia Swagger.
- No se toca upload temporal.
- No se toca persistencia, SQL ni repositories.
- No se mueve resolucion Cabinet Index a transacciones ni physical executor.

## Resultado esperado

Cuando el request trae `CabinetIndexSeed` o campos de indexacion, el contexto llega al orquestador con `StorageContext.CabinetIndexResolution` y/o `StorageContext.StorageEffectiveCamposIndexacion` resueltos. Requests legacy sin seed ni campos conservan el flujo anterior.

## Relacion con SCRUM-304

SCRUM-304 reutiliza las fuentes del provider RADICACION como referencia para resolver contexto de tipologias externas:

- `ra_sii_cache_exepediente`: expediente por matricula y gabinete.
- `ra_relacion_radicado_externo_expediente`: expediente por radicado externo.
- `ra_rel_copia_wf_produccion`: relacion workflow-produccion cuando aplique.

La regla de compatibilidad es no duplicar SQL si una fuente del provider ya resuelve el mismo dato bajo `DapperCrudEngine + QueryOptions`. Si se crea un repository especifico para tipologias, debe documentar por que no puede reutilizar directamente la fuente de almacenamiento.

## Mapa documental

| Documento | Proposito |
|---|---|
| `Tecnico/01-Modelo-De-Requerimientos.md` | Requerimientos funcionales/no funcionales y cobertura. |
| `Tecnico/02-Cambios-Tecnicos.md` | Cambios quirurgicos aplicados en el flujo de servicio y metadata. |
| `Tecnico/03-Funciones.md` | Funciones y puntos de extension relevantes. |
| `Tecnico/04-Contratos.md` | Contratos internos y reglas de propiedad de campos. |
| `Tecnico/05-Observabilidad.md` | Logs, etapas y trazabilidad de errores. |
| `Tecnico/06-Riesgos-Y-Compatibilidad.md` | Riesgos mitigados, residuales y compatibilidad. |
| `Integracion-Frontend/README.md` | Documento tecnico especializado para frontend: como usar el provider RADICACION, ejemplos de request completos, ownership de campos y diagnostico. |
| `Pruebas/README.md` | Evidencia de pruebas unitarias, E2E, concurrencia y rastros BD. |
| `Diagramas/Integracion-Almacenamiento/` | Diagramas especializados de integracion con almacenamiento: use case, resolution point, orquestador, persistencia y rastros BD. |
| `Diagramas/Provider-RADICACION/` | Diagramas especializados del componente provider: estrategias, fuentes legacy, ownership y trazabilidad interna. |
| `Prompts/` | Prompts de referencia que fijan alcance, decisiones y criterios E2E del provider RADICACION. |

## Evidencia E2E vigente

Las pruebas E2E obligatorias dejaron rastro real en BD para los gabinetes usados durante refinamiento:

| Ruta | Gabinete | Estrategia | Documento | Inventario | Anexo |
|---|---|---|---|---|---|
| Radicado interno con anexo | `CORRESPO` | `internal_radicado_plantilla` | `CORRESPO.ID=9979` | `registro_producion_documental.ID_REGISTRO_PRODUCION_DOCUMENTAL=23054` | `ra_anexos_respuesta.id_anexo_respuesta=162` |
| Radicado externo | `ESAL` | `provider_specific_external` | `ESAL.ID=5237` | `registro_producion_documental.ID_REGISTRO_PRODUCION_DOCUMENTAL=23055` | No aplica, no se envio `IdRespuestaRadicado` |
| Radicado-only sin respuesta | `CONTABIL` | `internal_radicado_plantilla` | `CONTABIL.ID=16183` | `registro_producion_documental.ID_REGISTRO_PRODUCION_DOCUMENTAL=23053` | No aplica, no se envio `IdRespuestaRadicado` |
