## Context

SCRUM-472 / 06A prepara el formulario antes de 06 (confirmación). Ver `proposal.md`. El prompt vigente agrega aprobación previa sin operationId respecto al texto inicial de Jira; se conservan ambos antecedentes. La inspección es estática/local, no certifica BD de Production.

`ServiceSolicitaEstructuraRespuesta` puede llamar `ActualizaIdTareaWfPorRadicadoAsync` cuando no encuentra respuesta por tarea. Su proyección no incluye todos los campos del modelo. Los repositorios de firmas autorizadas y tipos activos devuelven `[]` ante fallo; correo usa vacío para distintas ausencias de configuración. No se pueden componer directamente como preparación segura.

## Context Reference

- `openspec/context/multi-repo-context.md`: HEAD y estado local por repo.
- `openspec/context/OPSXJ_BACKEND_RULES.md`: interfaces junto a clases según patrón local, Controller -> Service -> Repository, AppResponses, try/catch en fronteras, DapperCrudEngine/QueryOptions y pruebas.
- `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md` y `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md`.
- `Docs/Architecture/GestionRespuesta/Respuestas/Core/Implementacion/BackEnd/06A-BE-preparacion-formulario.md`, contrato 01 y guía del paquete.
- Arquitectura, contraste de código, flujo legacy y progreso/aprobación bajo `Docs/Architecture/GestionRespuesta/Respuestas/Core/Exploracion/`.
- Inventario y matriz propios: `Docs/GestionCorrespondencia/GestionRespuesta/Core/SCRUM-472-preparacion-formulario/`.

Dependencias: DTOs/modelos -> Repository -> Services -> API -> integración Core. Contrato indispensable: preparación 01 / SCRUM-473. Sin dependencia de ejecutores 02–05, de confirmación 06 ni EMAIL-SERVICE. Consumidor posterior: 11A React.

## Goals / Non-Goals

**Goals:** consulta repetible sin escrituras, contexto autorizado, distinción ausencia/conflicto/fallo, aprobación visible, reglas justificadas y referencia verificable.

**Non-Goals:** confirmar/formalizar, mutar Workflow/maestros, adjuntos en payload, corregir correo localmente, PDF, firma, expediente, operación durable, proveedor de correo, cambios React o migración general de errores.

## Decisions

### Contrato implementado y evidencia de fuentes

La ruta aditiva ya implementada es `GET /api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/preparacion?idTareaWf=...`. Nombres/tipos/nulabilidad/casing y estados HTTP definitivos de este corte están en `Docs/GestionCorrespondencia/GestionRespuesta/Core/SCRUM-472-preparacion-formulario/05-Contratos-Api.md`. No cambia el serializador global; los DTO nuevos usan JsonPropertyName explícito. Los párrafos de propuesta inicial siguientes conservan el razonamiento de diseño y se concretan en ese contrato.

Lecturas SELECT a INFORMATION_SCHEMA y configuración de Development verificaron los campos reales y valores de canal 0/1 y firma/correo nullable; evidencia sanitizada en `Evidencias/04-Esquema-Solo-Lectura-Development.json`. No se encontró vínculo decisión-documento/versión ni fuente confirmada del requisito obligatorio de aprobación. La consulta informa requerida null y evidencia no verificada, o pendiente según solicitudes, y bloquea; no inventa aprobación ni un campo nuevo. Esta limitación se mantiene para 06 y es visible desde preparación.

Referencia implementada: v1:SHA256 de contexto/política/solicitudes/correo/firmantes/tipos y huellas del contenido persistido del editor RAD_GESTION_RESPUESTA. Cambios de HTML afectan la referencia incluso si la fecha no cambia. No persiste operación, no devuelve contenido ni promete snapshot transaccional.

### D-01 — Contrato aditivo acordado con 01

La sección «CONTRATO DE PREPARACION DEL FORMULARIO» de `Docs/Architecture/GestionRespuesta/Respuestas/Core/Implementacion/BackEnd/01-BE-contratos-estados-permisos.md` está disponible en el repositorio, versionada en `b7dd8e81`. Proporciona los requisitos semánticos para concretar ruta/casing/DTO/OpenAPI tras inventariar código y consumidores. No se exige al usuario otra versión ni la implementación completa de SCRUM-473. Candidata sin colisión observada: `GET /api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/preparacion?idTareaWf=...`. Es diseño, no endpoint existente. Los IDs son referencias a comprobar, nunca autoridad. No aceptar empresa/alias/actor/plantilla/destinatario autoritativos del cliente.

Payload lógico: contexto, principal/condición del correo, aprobación, candidatos/selección de firmante, tipos activos, tres políticas y referencia de concurrencia. Representación, códigos/HTTP status y versionado deben acordarse con 01 antes del DTO. No ampliar la respuesta legacy como atajo.

### D-02 — Autorización anterior a divulgación

Controller delgado con `[ApiController]`, `[Authorize]`, validación de claims existentes `defaulalias`/`usuarioid`. Servicio verifica pertenencia respuesta-radicado-tarea, empresa, área y permisos desde fuentes confiables antes de cargar correo/firmantes. ID conocido o propietario en un resumen no sustituyen autorización por objeto. No inventar permiso, suplantar propietario ni usar React como autoridad.

### D-03 — Lecturas puras y resultados distinguibles

Reutilizar lectura primaria de estructura, no el servicio que sincroniza tarea. Ausencia/conflicto se devuelve explícitamente, sin reparar asociación desde GET. Resultados tipados de consulta separan datos/ausencia/fallo y conservan causa segura. Preferir adaptador/sobrecarga focal compartiendo consulta y preservando las firmas existentes.

Correo diferencia valor ausente, configuración insuficiente y fallo técnico. Firmas/tipos no convierten fallo de Dapper en lista vacía. Nuevas lecturas con DapperCrudEngine + QueryOptions, valores parametrizados y nombres dinámicos solo de catálogo confiable. No copiar SQL concatenado legacy.

### D-04 — Aprobación independiente de operación

Consultar solicitudes vigentes de la respuesta, no solo resumen ni propietario. Fecha de decisión no prueba aprobación: la anulación legacy también la escribe. Distinguir no requerida, requerida sin solicitar, pendiente, desfavorable/anulada, aprobada vigente y evidencia desconocida/desactualizada. No inventar códigos legacy ni mayoría/unanimidad.

Toda solicitud vigente pendiente bloquea aunque solicitarla fuera opcional. Política obligatoria exige decisión positiva y vínculo documento/versión vigente; evidencia insuficiente bloquea. Mostrar formulario y motivos sin operationId. Mostrar estado no concede firmantes. `HasPendingApprovalAsync` no acredita decisión positiva ni vigencia documental.

### D-05 — Resolvedor de política único sin efectos

Por casilla devolver valor inicial, aplicabilidad, obligatoriedad, edición y razón. Ver matriz del ticket. Fuente legacy: `Retorna_estado_envio_respuesta` -> `tipo_doc_entrante.resp_correo_fisico_electronico`, distinto del catálogo `ra_tipo_respuesta`.

Legacy 0 obliga centro y permite correo; la otra rama obliga correo y permite centro. Verificar dominio completo/equivalencia moderna antes de codificar: no transformar cualquier valor distinto de 0 en electrónico. Firma 1 obliga; 0/NULL no exige; otros valores invalidan configuración. El modelo actual no nullable no prueba NULL; no fabricar 0. Ausencia de exigencia no autoriza firma opcional. Correo certificado determina modalidad, no firma del PDF ni activación del canal. EMAIL-SERVICE diferido se informa separado de obligaciones.

### D-06 — Firmante y principal resueltos por servidor

Resolver plantilla/destinatario antes del correo. Principal de solo lectura: ausente/inválido permite visualizar, bloquea elegibilidad electrónica futura y se corrige fuera del formulario mediante gestión autorizada existente, seguida de recarga. No inventar pantalla/permiso; copias no sustituyen principal.

Sin aprobación no pasar 0 al orquestador de firmas, que exige ID positivo: componer consultas de principal y firmas autorizadas respetando actor/alcance. Con aprobación positiva vigente, incluir candidatos realmente permitidos por la solicitud y autorización actual. Conservar ID/nombre/cargo estructurados; no separarlos desde un dropdown concatenado. Candidato previo solo si sigue autorizado; ambigüedad exige elección y cero candidatos bloquea. Certificado default no selecciona firmante.

### D-07 — Referencia verificable sin operación persistida

Reutilizar identidad/versión documental y referencia verificable de política/aprobación. Mecanismo exacto pertenece a 01; no afirmar rowversion existente ni confiar en snapshot cliente. Futuro 06 relee servidor y rechaza cambios relevantes. Confirmación permanece deshabilitada incluso con requisitos satisfechos.

### D-08 — Errores y compatibilidad

Alcance previsto `new_api`; adaptaciones explícitas de errores existentes requieren además evidencia de compatibilidad, sin migración general. ERR-01..08: Code estable/UserMessage funcional/message conservado, requestId, Stage/Operation/TechnicalCode/TechnicalDetail disponibles; preservar causa también en resultado fallido. Sanitizar antes de truncar: sin excepciones crudas, SQL, rutas, secretos o datos documentales. Logs correlacionados con stage/operation/errorCode/metaStatus/durationMs y usuario pertinente, sin payload sensible.

Reutilizar patrón ErrorCatalog/ErrorDescriptor/ErrorResponseFactory existente. Inspeccionar serialización y resolución HTTP reales. Diagnóstico seguro también en Production, observable en Network. Revisión final en `architecture-review.json.apiErrorReview`: ocho requisitos, hashes de código/pruebas/resultados ejecutados y commits por repo. Esta planificación no aprueba runtime ni se acredita por build/prompt-review.

### D-09 — Rutas y DI modular

Áreas previstas para piezas nuevas, sujetas a contrato/inventario:

| Repo | Área |
|---|---|
| DocuArchi.Api | `Controllers/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/` |
| MiApp.DTOs | `DTOs/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/` |
| MiApp.Models | `Models/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/`, solo proyecciones faltantes con esquema verificado |
| MiApp.Repository | `Repositorio/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/` y adaptaciones focales de lecturas existentes |
| MiApp.Services | `Service/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/` |
| DocuArchiCore | pruebas, OpenSpec y documentación propia de SCRUM-472 |

DI scoped en `GestionCorrespondenciaRespuestaServiceCollectionExtensions`. El prompt específico prevalece sobre la regla genérica antigua de registros directamente en Program.cs. No crear capas sin necesidad. Traspasos enlazan AGENTS del coordinador y ERR-01..08; no se heredan a satélites.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Final integration PR: DocuArchiCore https://github.com/miguelurueta/DocuArchiCore/pull/737

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | contrato 01 acordado, serialización y compatibilidad |
| 2 | MiApp.Models | implementation | repo_build | none | solo proyecciones necesarias con esquema; omitir si no hay diff |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.DTOs, MiApp.Models | lectura pura, aislamiento y causa |
| 4 | MiApp.Services | implementation | repo_build | MiApp.Repository, MiApp.DTOs | matriz, aprobación y selección |
| 5 | DocuArchi.Api | implementation | repo_build | MiApp.Services | HTTP serializado, DI y Production |
| 6 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Models, MiApp.Repository, MiApp.Services, DocuArchi.Api | pruebas focales, ERR-01..08 y reconstrucción del conjunto final |

Los cinco satélites tienen diff funcional real y se declararon `implementation_required` en sync/estado antes de primera publicación, corrigiendo la clasificación inicial de preparación. No se agregó capacidad ni repo al alcance original; el plan inicial se conserva en evidencia. Models aporta proyecciones y se incluye en el gate final. La tabla define el orden; el usuario autorizó posteriormente los merges con CI aprobado y ventana pública temporal, seguida de restauración a privado. Ver Evidencias/11-Publicacion-Y-Merges.json de la carpeta técnica SCRUM-472. El baseline inicial no acredita la API; la evidencia posterior de implementación se registra separadamente.

## Risks / Trade-offs

- Requisitos semánticos 01 disponibles, todavía sin representación pública final -> concretar DTO/OpenAPI dentro del refinamiento de preparación y comprobar compatibilidad; no es un bloqueo que requiera otro archivo del usuario.
- Valores de canal/aprobación incompletos -> verificar catálogo/escritores/esquema en entorno autorizado, sin defaults permisivos.
- Consultas que pierden causa -> adaptación focal y regresión de consumidores existentes.
- Lecturas concurrentes -> referencia verificable y futura revalidación; no prometer snapshot transaccional inexistente.
- Cambio local `DocuArchi.Api.csproj.user` -> conservar fuera del ticket. Satélites inspeccionados están en `main`; preparar ramas antes de editar.

## Migration Plan

Cerrar contrato 01 y matriz; preparar ramas; implementar aditivamente; probar consumidores y contrato nuevo; revisar ERR-01..08 con evidencia; reconstruir conjunto final; publicar solo con gates satisfechos y `-MeasurePublish`. No autoriza escritura/migración de BD. Reversión: retirar consumo nuevo y revertir cambios aditivos en orden inverso, conservando evidencia histórica.

## Estado de fuentes y verificaciones pendientes

**B-01 cerrado:** la fuente de preparación 01 está en el repo, incluida su sección contractual explícita. La solicitud previa al usuario de ruta/commit/PR adicional era innecesaria. Continúa el refinamiento técnico contra esa fuente y el código inspeccionado; no registrar aprobación de implementación antes de completarlo. Su revisión textual no acredita runtime.

**B-02 diagnosticado para este corte:** canal 0/1 y campos nullable verificados en Development; firma opcional sin autorización acreditada no se habilita. La falta de fuente obligatoria/vínculo documental de aprobación se representa explícitamente con bloqueo y requerida null. No está resuelta para la futura confirmación 06 ni se presenta como aprobación positiva. La consulta de preparación puede entregarse con esta condición visible y confirmación deshabilitada.
