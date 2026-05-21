# SCRUM-209 Metadata ListaDocumentosRadicados

## 1. Identificacion
- Ticket Jira: `SCRUM-209`
- Titulo: `ACTUALIZA-API-LISTA-DOCUMENTOS-RADICADOS`
- Change OpenSpec: `scrum-209-actualiza-api-lista-documentos-radicados`
- Fecha documento: `2026-05-21`
- Version documento: `v1.0`

## 2. Tipo de cambio
- Naturaleza: actualizacion sobre feature existente (`SCRUM-205`).
- Ruta API: sin cambios.
- Contrato base `AppResponses<T>`: sin cambios.

## 3. Repos impactados (segun sync)
| Repositorio | Estado |
|---|---|
| DocuArchiCore (coordinador) | Implementacion OpenSpec/documentacion en curso |
| DocuArchi.Api | `traceability_only` (sin diff real publicado) |
| MiApp.Services | `implementation_required` (PR en revision) |
| MiApp.Repository | `traceability_only` (sin diff real publicado) |
| MiApp.DTOs | `traceability_only` (sin diff real publicado) |
| MiApp.Models | `traceability_only` (sin diff real publicado) |
| DocuArchiCore.Abstractions | `no_code_change` |
| DocuArchiCore.Web | `no_code_change` |

## 4. PRs relacionados
- DocuArchiCore: `https://github.com/miguelurueta/DocuArchiCore/pull/275`
- MiApp.Services: `https://github.com/miguelurueta/MiApp.Services/pull/147`

## 5. Criterios de aceptacion del cambio
| Criterio | Estado esperado |
|---|---|
| `hierarchical` sin regresion | Cumplido por pruebas |
| `flatDocuments` simplificado | Cumplido por pruebas |
| Fallback `TIPODOCUMENTO` -> `DOC {ID}` | Cumplido por pruebas de contrato |
| Payload `ver_documento` compatible | Cumplido |
| Claims y errores controlados | Cumplido |

## 6. Evidencia y validaciones
- OpenSpec validate:
  - `openspec validate scrum-209-actualiza-api-lista-documentos-radicados --strict`
- Evidencia de pruebas:
  - referenciar salida de test en PR y en `SCRUM-209-Pruebas.md`.

## 7. Referencias cruzadas
- `Docs/GestorDocumental/Documentos/ListaDocumentosRadicados/SCRUM-209-Arquitectura.md`
- `Docs/GestorDocumental/Documentos/ListaDocumentosRadicados/SCRUM-209-Implementacion-Detallada.md`
- `Docs/GestorDocumental/Documentos/ListaDocumentosRadicados/SCRUM-209-Integracion-Frontend.md`
- `Docs/GestorDocumental/Documentos/ListaDocumentosRadicados/SCRUM-209-Pruebas.md`
- `Docs/GestorDocumental/Documentos/ListaDocumentosRadicados/SCRUM-209-Observabilidad.md`
- `Docs/GestorDocumental/Documentos/ListaDocumentosRadicados/SCRUM-209-Seguridad.md`
