## Context

- Jira issue key: SCRUM-505
- Jira summary: RBAC-02 — Gestionar perfiles y asignaciones de usuarios (6 APIs)
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-505

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08)
- Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08): validacion local al cierre, sin tareas nuevas en CI.
- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

OPSXJ-MANAGED-BEGIN:opsxj-prompt-91f3e25943546962e6a6834c927b0f0e Fuente: .tmp/rbac-jira-publicacion/02-perfiles-usuarios.md <!-- opsxj: {"id":"rbac-admin-02-perfiles-usuarios","group":"backend","summary":"RBAC-02 — Gestionar perfiles y asignaciones de usuarios (6 APIs)","dependsOn":["rbac-admin-01-base-consultas"]} -->

Publicación Jira del prompt: D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Administracion/Core/SCRUM-PENDIENTE-plan-implementacion-rbac/PROMPT-02-GESTION-PERFILES-Y-USUARIOS-RBAC.md
SHA256 original: fc83c76b06cead799de53150bd239df849400f29676bb59347a8972bc50a07ea
Las reglas comunes completas están anexas a RBAC-01, predecesor de este lote. Aplicarlas junto con este prompt; no reconstruir la base en las entregas siguientes. Resolver enlaces locales desde el archivo original indicado.

# PROMPT 02 — Gestión de perfiles y asignaciones de usuarios

Estado: instrucciones de implementación, no APIs implementadas. SCRUM pendiente. [Orden y alcance](PLAN-DE-PROMPTS.md).

Base: `/api/administracion/seguridad/rbac`.

| ID | Método y ruta relativa | Objetivo |
|---|---|---|
| R08 | POST `/usuarios/{usuarioId}/perfiles/{perfilCodigo}/asignar` | Asignar o reactivar explícitamente una relación, conservando las demás. |
| R09 | POST `/usuarios/{usuarioId}/perfiles/{perfilCodigo}/revocar` | Desactivar la relación concreta y conservar su auditoría. |
| R12 | POST `/perfiles` | Crear perfil vacío, con código único y auditoría. |
| R13 | PATCH `/perfiles/{perfilCodigo}` | Editar nombre/descripción; no cambiar código, miembros o permisos. |
| R14 | POST `/perfiles/{perfilCodigo}/activar` | Activar con revisión de impacto y de toda concesión que se recuperaría. |
| R15 | POST `/perfiles/{perfilCodigo}/desactivar` | Desactivar globalmente preservando relaciones/historia. |

## Reglas y alcance de esta entrega

Tipo: API nueva. Alcance exclusivo: R08/R09/R12..R15 (seis operaciones de perfil y usuario–perfil). Consumir los contratos y servicios del prompt 01; no volver a implementar soporte, DDL, seeds, políticas, consultas ni los comandos permiso–perfil de BE-04.

Leer y transportar [REGLAS-COMUNES-RBAC.md](REGLAS-COMUNES-RBAC.md) con el prompt; contiene las reglas transversales y la propiedad del soporte compartido. Aplicar explícitamente [ERR-01..08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Exigir evidencia HTTP serializada, causa/sanitización/correlación/Production, XML y revisión semántica de métodos afectados, y documentación contrastada con fuentes vigentes. Un PASS textual o build no acredita comportamiento.

## Objetivo y dependencias

Implementar seis operaciones: crear/editar/activar/desactivar perfiles y asignar/reactivar/revocar su relación con usuarios. Consumir los contratos, seguridad y auditoría del [primer prompt](PROMPT-01-BASE-Y-CONSULTAS-RBAC.md). No volver a construir el soporte compartido ni implementar aquí permiso–perfil, que corresponde a BE-04. Las pruebas y documentación son parte de esta entrega.

### 1. Gestionar el perfil

1. R12 crea un perfil vacío con código único y actor/UTC del servidor. Probar duplicado/código ambiguo, ausencia de miembros/permisos implícitos, evento atómico, fallo de auditoría y replay de creación conforme al contrato aceptado.
2. R13 modifica únicamente nombre/descripción con comprobación de metadatos/estado esperados bajo lock. Rechazar código, activo, miembros o permisos inyectados. Probar conflicto concurrente, no-op e historia preservada.
3. R14 activa revisando todos los enlaces que recuperarían efecto, su delegabilidad y los miembros afectados; no tratarlo como perfil vacío. R15 desactiva globalmente preservando relaciones/historia. Probar perfiles protegidos, actor afectado, vías alternativas de permisos, expectativas, no-op y rollback. No borrar físicamente ni cambiar códigos.

### 2. Asignar y remover personas del perfil

4. R08 asigna una relación ausente o reactiva explícitamente una inactiva, sin sustituir otras asignaciones del usuario. Validar persona y perfil existentes/habilitados para una concesión, identidad de Gestión y todos los permisos delegados dentro de la misma transacción. Registrar asignado_por/en y motivo; limpiar la revocación al reactivar conforme al contrato, conservando la historia en eventos.
5. R09 revoca exclusivamente la relación usuario–perfil, conservando asignado_por/en y registrando revocado_por/en/motivo. No bloquear automáticamente la retirada porque la persona ya esté inactiva. Probar ausencia/inactividad con expectativa coincidente sin fabricar filas ni renovar autoría original por repetir el comando.
6. Probar un usuario con varios perfiles: unión deduplicada, perfil retirado y permiso aún concedido por otra vía. Probar autodelegación, perfil reservado, destinatario distinto del actor y cambios concurrentes del perfil/autoridad, sin concesiones indirectas inesperadas.

### 3. Aceptar y documentar esta entrega

7. Probar cada transición/no-op/replay, key divergente/cruzada, concurrencia, errores de auditoría, rollback secundario y commit incierto. Verificar filas/eventos reales del fixture y el diagnóstico HTTP sanitizado; no solo status ni mocks.
8. Reutilizar el inventario E2E y login real del proyecto para el recorrido consultar ->crear o elegir perfil ->asignar usuario ->revocar ->nuevo login. Contrastar permiso efectivo actual frente a JWT anterior; no prometer invalidación automática. Completar la integración con BE-04 cuando esté disponible.
9. Ejecutar regresión de las ocho consultas, auditoría y soporte compartido, con contrato HTTP Production y pruebas de aislamiento. Entregar inventario/firmas, casos, cuatro vistas y secuencias por endpoint con evidencia ERR/LEG/DOC, commits por repo y estado del provisionamiento manual.

**Salida:** seis operaciones aceptadas, conservando identidad, perfiles múltiples, trazabilidad y compatibilidad. Cuando se autorice publicación, aplicar ventana pública de los repositorios necesarios, verificar validación antes del merge y restaurar PRIVATE en finally, incluso ante error. Ejecutar este prompt no autoriza publicar ni modificar visibilidad por sí mismo. OPSXJ-MANAGED-END:opsxj-prompt-91f3e25943546962e6a6834c927b0f0e

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Nombrar metodos C# nuevos/modificados con verbo en espanol y objeto/finalidad; XML util encima de metodos, interfaces y constructores incluidos primarios: summary, param reales no vacios y returns cuando aplica. Conservar Async y justificar nombres impuestos por framework/dependencia/contrato compatible. Sin renombrado general historico.
- Validar codigo afectado y registrar revision semantica por miembro/hash en architecture-review.json.codeReadabilityReview; incluir norma LEG-01..08 y AGENTS.md explicitamente en traspasos a repos hermanos.
- Al construir APIs, implementar y probar ERR-01..08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md; incluir estas obligaciones en traspasos a repos hermanos.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-505-rbac-02-gestionar-perfiles-y-asignacione.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/807

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | Contratos aditivos cerrados y compilación correctos |
| 2 | MiApp.Models | implementation | repo_build | none | Modelos internos compatibles y huellas anteriores preservadas |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.Models | Transacciones, guardas, expectativas y fixture MySQL correctos |
| 4 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Models, MiApp.Repository | Impacto efectivo, validación, mapping y errores correctos |
| 5 | DocuArchi.Api | consumer | repo_build | MiApp.DTOs, MiApp.Models, MiApp.Repository, MiApp.Services | Seis comandos y dos GET ampliados probados por HTTP Production |
| 6 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Models, MiApp.Repository, MiApp.Services, DocuArchi.Api | Cinco PR backend mergeadas, manifiesto de SHA, reconstrucción integrada, pruebas y API/Swagger correctos; ERR/LEG/DOC vigentes y entrega local final verificada |

## Decisiones concretas SCRUM-505

Acuerdos de alcance del usuario: seis comandos de perfil/usuario-perfil, ampliación R06, impacto efectivo, expectativas y replay. Fuentes inspeccionadas: rutas de REGLAS-COMUNES-RBAC.md, soporte y consultas de SCRUM-504, fixture MySQL y host HTTP Production existentes. Contexto: `openspec/context/multi-repo-context.md`. Las rutas homólogas ya están autorizadas por el prompt original; no se solicita otra confirmación de ubicación.

### D-01 Propiedad e integración
API: `Controllers/Administracion/Seguridad/Rbac/`; DTOs: `DTOs/Administracion/Seguridad/Rbac/`; Models: `Models/Administracion/Seguridad/Rbac/`; Services: `Service/Administracion/Seguridad/Rbac/`; Repository: `Repositorio/Administracion/Seguridad/Rbac/`. Interfaces junto a implementación, AutoMapper para proyección, DI solo en AddAdministracion. Core conserva pruebas/tooling, OpenSpec y documentación propia `Docs/Administracion/Seguridad/Core/SCRUM-505-gestion-perfiles-usuarios-rbac/`, enlazando SCRUM-504. Sin React, DDL nuevo, aprovisionamiento runtime, R10/R11, publicación o cambios de visibilidad automáticos. El esquema del fixture/base ya documentado se reutiliza; no hace falta solicitar otra estructura.

### D-02 Contratos de seis comandos
Base `/api/administracion/seguridad/rbac`. R08/R09 POST `/usuarios/{usuarioId}/perfiles/{perfilCodigo}/asignar|revocar`; R12 POST `/perfiles`; R13 PATCH `/perfiles/{perfilCodigo}`; R14/R15 POST `/perfiles/{perfilCodigo}/activar|desactivar`. Claims `perm` respectivos: ADM_RBAC_USUARIO_ASIGNAR, ADM_RBAC_USUARIO_REVOCAR, ADM_RBAC_PERFIL_CREAR, ADM_RBAC_PERFIL_EDITAR y ADM_RBAC_PERFIL_ESTADO. Token y autoridad vigente requeridos; actor/empresa/módulo/alias se acreditan en servidor. Header Idempotency-Key: GUID canónico D, no vacío. DTOs cerrados rechazan propiedades desconocidas. Motivo obligatorio 1..250 caracteres latin1 sin NUL. EstadoEsperado: ausente/activo/inactivo; R12 exige ausente y R13 exige NombreEsperado y DescripcionEsperada nullable explícitos. Crear exige Codigo/Nombre/Descripcion, edición Nombre/Descripcion; no acepta Activo ni identidades de servidor.

### D-03 Snapshot e impacto
R02 detalle de perfil existente admite consulta opcional `OperacionImpacto=asignar|revocar|activar|desactivar`, con `UsuarioImpactoId` positivo exclusivamente para asignar/revocar. Sin estos filtros conserva contrato. Previsualización aditiva en `meta.Metadata.Impacto`, no nueva ruta ni sustitución de data. Requiere capacidad de consulta y de operación en token y fuente vigente; aplica las mismas guardas de delegación que el comando. Devuelve Operacion, EstadoAnterior, EstadoActual previsto, HuellaImpacto, UsuariosAfectados, RequiereNuevoLogin. Lectura coherente completa, independiente de paginación: perfil, contenido y enlaces, miembros/personas y todos sus perfiles/vías alternativas relevantes, con estados y autoría/fechas. Solo IDs y estados internos para cálculo; no publicar snapshot ni listado de personas afectadas.

Huella versión 1 SHA256 de JSON canónico UTF8 con actor, empresa, módulo, operación, perfil, destinatario y snapshot ordenado por claves numéricas/códigos ordinales. Diferente orden no cambia huella; reemplazo con mismo conteo, cambios de vía alternativa, estados o autoría relevantes sí. Sin nuevas columnas. UsuariosAfectados cuenta personas activas cuyo conjunto deduplicado de permisos ADM_ efectivos cambia; no equivale a cantidad de miembros. RequiereNuevoLogin se recomienda si hay cambio efectivo (UsuariosAfectados>0); no invalida JWT. El hash no autoriza y no sustituye expectativas.

### D-04 Transiciones y guardas
R12 crea vacío e inactivo; duplicado/variante de collation 409, no reactivación implícita. R13 edita exclusivamente metadatos si estado y valores esperados coinciden ordinalmente (null distinto de vacío). Ambos impiden perfil reservado; R13/R14/R15 impiden modificar perfil propio del actor. R08 requiere persona/perfil activos, tercero y todo contenido concedible; reactivación conserva historia en eventos y limpia revocado_por/en. R09 admite persona/perfil inactivos y relación ausente/inactiva como no-op si expectativa coincide, sin fabricar fila ni reescribir autoría; revocación preserva asignado_por/en. R14 revisa todo contenido que recobra efecto y R15 preserva relaciones. Perfil ADMIN_SEGURIDAD_RBAC protegido; códigos no ADM_ o ADM_RBAC_ no delegables. Mutaciones con cerrojo compartido y reautorización; cada rechazo revierte toda la unidad.

### D-05 Idempotencia y resultado
Reutilizar RbacRegistroComandoRepository y adm_rbac_gestion_evento: primero reautorizar/resolver clave, luego callback solo para comando nuevo, comprobar estado/metadata e impacto bajo transacción antes de mutar. HuellaImpactoEsperada requerida en los cuatro comandos con impacto e incluida en huella de solicitud; no exigida en crear/editar. Campo nullable omitido de serialización cuando null para conservar huellas antiguas del soporte SCRUM-504. Misma clave/intención reproduce resultado histórico y HTTP original; clave con payload/contexto distinto 409. No-op nuevo genera evento cambio falso; replay no genera evento. Exponer CambioAplicado, EstadoAnterior, EstadoActual, Reproducido, UsuariosAfectados, RequiereNuevoLogin; HTTP 201 crear, 200 demás. No publicar clave, cuerpo, motivo o huella de solicitud; RequestId actual. Resultado incierto conserva diagnóstico y permite reconciliar repitiendo la misma intención. GET posterior fallido no deshace comando confirmado. Invariantes previas del soporte para comandos sin huella siguen compatibles.

### D-06 R06 compatible
`GET /usuarios/{usuarioId}/perfiles?PerfilCodigo=X` aplica coincidencia exacta parametrizada a COUNT y filas. Sin filtros adicionales que oculten relaciones, Total=0 demuestra ausencia al instante de lectura; página vacía no la demuestra. Activo del perfil, persona y vínculo siguen separados. Mantener array/meta/paginación y los otros filtros exclusivos de auditoría rechazados.

### D-07 Errores, evidencia y pruebas
Aplican ERR-01..08 y LEG-01..08 de Docs/Architecture/Core/; conservar AppResponses y catálogo/fábrica actuales, sanitización controlada, causa primaria/secundaria, correlación y diagnóstico Production. HTTP serializado y persistencia real del fixture aislado deben probar cada transición/no-op/replay, key divergente, reautorización, concurrencia, rollback e incierto. Reutilizar inventario/login/runner E2E y explicar límites. No escribir en docuarchi durante pruebas. DOC-01..08 local con cuatro diagramas propios por API modificada/nueva, inventario, funciones y consumo frontend; sin tareas CI nuevas. Traspasos incluyen explícitamente AGENTS.md y los tres enlaces normativos absolutos del coordinador, commits/fuentes y evidencia ERR por requisito, LEG por miembro/hash y DOC vigente; no certificarlos solo por build o prompt-review.

### D-08 Cierre integrado y aptitud de despliegue
La validación final es obligatoria sobre los SHA realmente mergeados y el manifiesto de reconstrucción. Usar `opsxj:workspace:reconstruct` con el manifiesto cuando corresponda y entrega local final administrada; no duplicar resultados si el mecanismo vigente aporta evidencia equivalente y verificable. Requerir build Release integrado, pruebas aplicables y API/Swagger/smoke. CI de cada PR intermedio no sustituye validación del conjunto final. No declarar despliegue productivo validado sin comprobar artefacto/configuración/secrets/SQL y humo del ambiente destino; este ticket no crea un pipeline de despliegue. No desactivar gates ni usar ForceIncompleteTasks. Si se autoriza publicación con ventana pública temporal, cerrar siempre a PRIVATE y verificarlo, incluso ante fallo.

### Precision de conflictos aprobada por el usuario (7.10)

Conservar HTTP/Code/Stage/Operation y distinguir estado esperado de huella obsoletos antes del DML; transportar causa interna controlada mediante Exception.Data, sin columnas nuevas. Solo proyectar causas y estados canonicos conocidos; exigir pruebas separadas y conservar fallback/commit incierto/replay. La verificacion visible posterior sobre docuarchi esta autorizada por el usuario sobre el perfil exclusivo 9, con el actor 141 y sin mutaciones para estos casos negativos. Esta autorizacion posterior exceptua esos casos visibles de la prohibicion inicial de escrituras de prueba; no habilita datos operativos ni cambios no solicitados.

### Precision de validaciones aprobada por el usuario (7.11)

Los seis comandos conservan HTTP 400, message/errors[].Code=RBAC_SOLICITUD_INVALIDA y Stage/Operation. La causa se transporta mediante Exception.Data interna y cerrada: clave ausente/invalida, motivo ausente/largo/con caracteres no admitidos. Services proyecta UserMessage y TechnicalCode/Detail solo para contexto de validacion conocido y sin causa de dependencia; no publica valores recibidos y mantiene el fallback desconocido y prioridad del resultado incierto. Reutilizar la fabrica existente, sin DTO nuevo, SQL, DDL o React. Acreditar HTTP Production serializado, correlacion con logs, privacidad, ausencia de llamadas a persistencia y regresion de las seis acciones; repetir los errores reales de R09 contra perfil 9/destinatario 136 con responsable 141, verificando fila y eventos sin cambios.

## Decision de alcance vigente: conservar desactivacion

El usuario retiro expresamente la eliminacion fisica. Se conserva el alcance de seis comandos y dieciseis APIs implementadas, con desactivacion de perfiles y preservacion de relaciones/auditoria. La propuesta de borrado, sus diez tareas, la capacidad adicional y la migracion asociada quedan retiradas; no se aplicaron al backend ni a docuarchi. No modificar claves foraneas ni crear un registro historico adicional para esa propuesta.

### Cierre compatible de errores y OpenAPI (7.7/7.9)

Mantener HTTP/Code/Stage/Operation y precisar comparar_metadatos solo con contexto acreditado sin inner ni commit incierto. Explicar discrepancia del nombre/descripcion esperados y accion de recarga, sin valores privados. Swagger declara estados y envelope existentes de las seis acciones; generar/inspeccionar el documento y probar respuesta runtime con regresion. No hay cambios de SQL/DTO, React ni eliminacion fisica.
