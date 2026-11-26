# Pruebas y evidencia

Esta página reúne el estado de validación del componente y preserva las corridas originales. `05-Pruebas.md` conserva la primera corrida de SCRUM-405. Las evidencias posteriores de SCRUM-503 se mantienen en su carpeta propia, sin reescribir los resultados anteriores.

## Estado posterior SCRUM-503 — 2026-11-26

| Nivel | Resultado y alcance |
|---|---|
| Pruebas aisladas | 158 PASS, cero fallos/omitidas; HTTP TestServer Production y MySQL desechable incluidos. |
| API real, listado | 43 comprobaciones PASS: OpenAPI, 40 consultas (cinco orígenes × ambas fachadas × configuración/solo filas × filtro normal/manipulado), versión inválida 400 y sin JWT 401. |
| API real, descriptores | 12 comprobaciones PASS: referencias/payloads, CanDelete=false y alias histórico RA, en ambas fachadas. |
| Identidad/datos | Carolina para PR/DA/MIG/WF; perfil base configurado para RA propio. IDs y total contrastados por SELECT independiente. |
| Producción | Registro 26393, expediente 575, CONTABIL/19263. No se exige admitir PR sin expediente. |
| Límite | Sin navegador, PATCH, DELETE, firma, reemplazo, versionado o cambios de expediente. El login conserva sus efectos normales de sesión. |

[Resultados y datos por origen](../SCRUM-503-listado-documental-permisos-acciones/24-Resultados-E2E-Reales.md), [evidencia consolidada](../SCRUM-503-listado-documental-permisos-acciones/Evidencias/029-e2e-real-consolidada.json) y [Production/proveedor controlado](../SCRUM-503-listado-documental-permisos-acciones/Evidencias/025-resolutores-referencias-pruebas.json).

El primer caso WF de Gestión de Respuesta pasó en operacional y Consulta lo rechazó según su resolución anterior de bandeja. La corrida completa utilizó la tarea 1116 de bandeja sin cambiar reglas/estados. Ese intento fallido se conserva en 029; las E2E de GESTION_CORRESPONDENCIA independiente y navegador no se acreditan. El caso histórico de SCRUM-407 omitido por el usuario mantiene ese resultado.

## Matriz histórica SCRUM-405/SCRUM-407

| Nivel | Cobertura | Resultado registrado |
|---|---|---|
| Build Release | Core y referencias satélite | aprobado |
| Unitarias/focales | normalización, contexto, autorización, capacidades y regresión CONSULTA | corrida focal inicial: 76 aprobadas; repetición quirúrgica 2026-09-20: 73 aprobadas, 0 fallidas, 0 omitidas |
| Contrato documental | inventario explícito de 13 documentos y 6 diagramas; sintaxis Mermaid; 12 fuentes; tipos, propietarios, sobrecargas, parámetros, retornos y DTOs por reflexión sobre ensamblados | corrida 2026-09-20: 4 aprobadas, 0 fallidas |
| Swagger operacional | documento `gestor-documental/swagger.json`, tres contextos, default y respuestas | corrida local 2026-09-20: RADICACION, GESTION_RESPUESTA, WORKFLOW_INBOX y HTTP 200/400/401/403/404/409/422/500 presentes |
| DI | controller/servicio/repositories resolubles desde extensión modular | aprobado |
| E2E live lectura | login/JWT, API compilada, Services, Repository/Dapper y MySQL | aprobado |
| E2E DELETE | fixture desechable, auditoría y compensación | no ejecutado; no certificado |
| E2E SCRUM-407 | matriz Workflow canónica read-only | **parcialmente aprobada y globalmente bloqueada**: contratos 200/401/403/409 reales PASS en dos identidades; falta únicamente el fixture activo de gestión con historial propio y asignación vigente ajena |

## Comandos reproducibles

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj -c Release --filter "FullyQualifiedName~ListaDocumentosRadicado|FullyQualifiedName~ContextoDocumental"
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~ContextoDocumental|FullyQualifiedName~ListaDocumentosRadicadosOperacional|FullyQualifiedName~DeleteDocumento"
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-build --no-restore --filter "FullyQualifiedName~Scrum405DocumentationContractTests"
node --test Tools/e2e-agent/test/scrum405ListaDocumentosRadicadoOperacional.live.e2e.test.js
node --test Tools/e2e-agent/test/scrum407ListaDocumentosWorkflow.live.e2e.test.js
git diff --check
```

El workflow `.github/workflows/reusable-multirepo-backend-build.yml`, paso `Validate documentation diagrams against compiled code`, incluye explícitamente `Scrum405DocumentationContractTests` en su filtro. La corrida local de 2026-09-20 compiló los repositorios participantes y terminó con `Superado: 4, Con error: 0, Omitido: 0`. Se conservó la advertencia `NU1903` existente para `Microsoft.OpenApi 2.3.0`; no corresponde a un fallo de esta prueba.

Esta validación automática detecta documentos o diagramas ausentes, sintaxis Mermaid fuera de la gramática admitida, archivos fuente trazados ausentes, símbolos inexistentes, métodos en propietarios incorrectos, sobrecargas ambiguas y diferencias de parámetros, retornos, propiedades o nulabilidad. No prueba por sí sola que el diagrama describa todo el comportamiento ni que todos los casos de uso estén cubiertos.

## Escenarios E2E observados

La corrida histórica de SCRUM-405 aprobó RADICACION (1 fila), WORKFLOW (11 filas), CONSULTA fail-closed, gabinete manipulado (409), mismatch Workflow, scope no soportado (422) y ausencia de JWT (401). Su evidencia sanitizada se guarda en `Tools/e2e-agent/reports/scrum-405-lista-documentos-radicado-operacional-live/summary.json`.

### Resultado real SCRUM-407 — actualizado 2026-09-20

Se ejecutaron dos corridas live read-only con identidades reales. Ambas resolvieron desde JWT los claims `defaulalias`, `defaulaliaswf`, `usuarioid` e `IdUsuarioRadicador`, levantaron la API compilada y recorrieron Controller, Service, Repository/Dapper y MySQL.

| Identidad | Escenario | Fixture | Resultado real |
|---|---|---:|---|
| `carolina.cruz`, Workflow 139, actividad 116 | `GESTION_RESPUESTA` directa y propia sin historial | tarea 933 | 200; 10 documentos reales |
| `carolina.cruz` | `GESTION_RESPUESTA` ajena/otra actividad | tarea 951, usuario 135, actividad 115 | 403 `GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN` |
| `carolina.cruz` | `GESTION_RESPUESTA` grupal sin usuario | fixture descubierto read-only en ruta 9 | 403 `GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN` |
| `carolina.cruz` | `WORKFLOW_INBOX` directa | tarea 910 | 200; documento real 15356 |
| `LUZ.AGUILERA`, Workflow 137, actividad 91 | `WORKFLOW_INBOX` directa | tarea 735 | 200; colección vacía válida |
| `LUZ.AGUILERA` | `WORKFLOW_INBOX` grupal sin usuario | tarea 741 | 403 `GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN` |
| `LUZ.AGUILERA` | `WORKFLOW_INBOX` ajena | tarea 744, usuario 62 | 403 `GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN` |
| `LUZ.AGUILERA` | otra actividad | tarea 944, actividad 96 | 403 `GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN` |
| `LUZ.AGUILERA` | radicado Workflow alterado | tarea 735 | 409 `GD_OPERATIONAL_DOCUMENT_CONTEXT_CONFLICT` |
| `LUZ.AGUILERA` | sin JWT | no aplica | 401 |
| `LUZ.AGUILERA` | regresión `RADICACION` | radicado `2600466700064`, gabinete `CORRESPO`, documento 10024 | 200; 1 fila; `Meta.SourceModule=RADICACION`; `Meta.CanDelete=false` |

Las comparaciones antes/después confirmaron cero escrituras de negocio. Los 200 vacíos de Workflow validan autorización y contrato; la recuperación de filas quedó demostrada tanto con Carolina como con la regresión RADICACION del documento 10024. La búsqueda read-only transversal recorrió rutas y usuarios, y no encontró ningún fixture que combinara historial propio, tarea canónica aún activa, asignación vigente a otro usuario, misma actividad efectiva, módulo de gestión y gabinete con `ENLASE`. `gestion-historial-no-concede-403` permanece `blocked/not-run`; no se fabricaron registros ni se alteró la base.

Evidencia preservada:

- `Tools/e2e-agent/reports/scrum-407-lista-documentos-workflow-live/summary-carolina-cruz-20260919.json`.
- `Tools/e2e-agent/reports/scrum-407-lista-documentos-workflow-live/summary-luz-aguilera-20260919.json`.
- `Tools/e2e-agent/reports/scrum-407-lista-documentos-workflow-live/summary.json` contiene la última corrida.

El 2026-09-20 el solicitante autorizó omitir `gestion-historial-no-concede-403` por no disponer del contexto/fixture. La excepción permite continuar el flujo, pero no convierte el escenario en PASS ni certifica ese comportamiento mediante E2E. Los demás escenarios ejecutables no presentan un fallo funcional.

## Criterio de certificación

Mocks, repositories en memoria o llamadas directas al servicio no sustituyen la E2E live. El DELETE continúa pendiente hasta disponer de un documento creado por la misma corrida, autorización explícita y verificación de auditoría/compensación; no se usarán datos preexistentes como fixture destructivo.
