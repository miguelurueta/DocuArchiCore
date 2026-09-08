# SCRUM-355 - Pruebas Consulta Previa

## Objetivo

Cerrar la calidad transversal de Consulta Previa Radicado con pruebas de arquitectura, contrato, seguridad, persistencia, DI, sanitizacion, deuda legacy y compatibilidad frontend.

## Alcance

Este ticket no agrega endpoints nuevos ni cambia comportamiento runtime. Consolida garantias sobre las APIs entregadas en SCRUM-350 a SCRUM-354:

- `GET /api/radicacion/consulta-previa/plantillas/{idPlantilla}/estructura`
- `POST /api/radicacion/consulta-previa/query`
- `GET /api/radicacion/consulta-previa/{radicado}/detalle`
- `POST /api/radicacion/consulta-previa/copiar-datos`
- `POST /api/radicacion/consulta-previa/anexar-expediente`
- `POST /api/radicacion/consulta-previa/relacionar`

## Repos Impactados

| Repo | Tipo | Motivo |
|---|---|---|
| DocuArchiCore | implementation_required | Pruebas focales, OpenSpec y documentacion tecnica. |
| DocuArchi.Api | traceability_only | Codigo productivo ya mergeado; se valida desde pruebas. |
| MiApp.DTOs | traceability_only | Contratos ya mergeados; se validan desde pruebas. |
| MiApp.Models | traceability_only | Modelos ya mergeados; se validan desde pruebas. |
| MiApp.Repository | traceability_only | Repositorios ya mergeados; se validan desde pruebas. |
| MiApp.Services | traceability_only | Servicios ya mergeados; se validan desde pruebas. |

## Resultado Esperado

El cierre debe permitir detectar regresiones si alguien vuelve a introducir controles WebForms, repositories directos en controller, respuestas fuera de `AppResponses<T>`, SQL dinamico desde request o archivos `.cs` planos en la raiz de servicios Consulta Previa.
