## Context

SCRUM-408 evoluciona la implementacion vigente de SCRUM-393. El endpoint es:

```http
GET /api/gestor-documental/tipologias-documentales
Authorization: Bearer <token>
```

La implementacion actual ya entrega V1 como arreglo y V2 como `TipologiasDocumentalesResponseDto`, resuelve obligatoriedad por tramite/direccion y conserva el ID canonico. La revision encontro estas brechas concretas:

- `ContextoTipologiaResolverService.CanResolveWorkflow` depende solo de `IdTareaWf`, por lo que puede ejecutar Workflow para otro contexto declarado.
- `TryResolveWorkflowAsync` fija `ContextoFinal=WORKFLOW`.
- `IsEntrante(null)` retorna entrada, incluso para V2.
- contextos validos, validacion y despacho estan distribuidos en colecciones y `switch` centrales.
- `GESTION_RESPUESTA` no existe en el contrato de Tipologias Documentales.

Fuentes obligatorias:

- `openspec/context/multi-repo-context.md`.
- `openspec/context/OPSXJ_BACKEND_RULES.md`.
- `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.
- documentacion y codigo de SCRUM-303, SCRUM-304, SCRUM-309 y SCRUM-393.
- contratos modernos de `ContextoDocumental`, que distinguen `GESTION_RESPUESTA` y usan tarea/ruta Workflow.
- legado `WebFormRespuestaRadicado.aspx.vb`, donde la tarea seleccionada es la correlacion operativa de la respuesta.

## Goals / Non-Goals

### Goals

- Hacer autoritativo el contexto declarado.
- Cerrar el fallback ambiguo de direccion en Radicacion V2.
- Agregar Gestion Respuesta con identidad funcional propia.
- Hacer extensible la resolucion mediante estrategias aisladas.
- Preservar contratos y reglas de SCRUM-393 y SCRUM-304/309.

### Non-Goals

- No cambiar `POST /api/gestor-documental/almacenamiento` ni su pipeline.
- No validar obligatoriedad al guardar o terminar Workflow.
- No crear un endpoint paralelo.
- No cambiar tablas, nombres de columnas ni el ID publico.
- No exigir `idRespuestaRadicado` sin evidencia.
- No modificar modelos persistentes.

## Decisions

### D-01 — SCRUM-408 es incremental sobre SCRUM-393

Se conserva la implementacion de politica global, reglas individuales, deduplicacion e ID canonico. Solo se modifica seleccion, validacion y resolucion de contexto.

### D-02 — El contexto declarado es autoritativo

`contexto` selecciona exactamente una estrategia. La presencia de `IdTareaWf`, `IdRutaWf` u otros campos no cambia esa seleccion. Campos adicionales pueden validarse o ignorarse segun la estrategia, pero nunca reclasifican el request.

### D-03 — V1 y V2 conservan su forma

Sin `versionContrato=2`, `data` continua siendo arreglo. Con V2 se conserva `TipologiasDocumentalesResponseDto`. No se renombran propiedades ni cambia su casing.

### D-04 — Radicacion V2 exige direccion explicita

`RADICACION` V2 requiere `IdTipoTramite > 0` y `TipoPlantillaTramite` canonico entrante o saliente. Ausencia o valor invalido produce `400`. V1 conserva su compatibilidad documentada y no se endurece incidentalmente.

### D-05 — Workflow conserva SCRUM-304/309

`WORKFLOW` requiere `IdTareaWf`. El backend resuelve la ruta desde la tarea; `IdRutaWf`, cuando se envia, es una pista que debe coincidir. Se reutilizan los providers actuales.

### D-06 — Gestion Respuesta reutiliza resolucion, no identidad

`GESTION_RESPUESTA` requiere `IdTareaWf`; `IdRutaWf` es opcional y verificable, igual que en Workflow. La evidencia moderna y legacy identifica la tarea como clave operativa suficiente para llegar a ruta y tramite. No se exige `IdRespuestaRadicado`.

La estrategia puede reutilizar un componente interno comun de resolucion tarea/ruta/tramite, pero el resultado mantiene:

```text
ContextoSolicitado = GESTION_RESPUESTA
ContextoResuelto = GESTION_RESPUESTA
```

### D-07 — Estrategias por contexto

El coordinador normaliza el literal, obtiene exactamente una estrategia registrada y delega validacion/resolucion. Cada estrategia declara un identificador unico. Contextos duplicados fallan al construir el coordinador o al iniciar la aplicacion.

No se usa service locator. Las estrategias se inyectan como coleccion mediante DI modular.

### D-08 — Resultado interno comun

Las estrategias producen un resultado interno con contexto solicitado/resuelto, clave efectiva, direccion, fuente y error funcional. El servicio coordinador conserva la construccion de `AppResponses<T>` y la deduplicacion de SCRUM-393.

### D-09 — Repositories actuales primero

Radicacion usa las operaciones por tramite/direccion existentes. Workflow y Gestion Respuesta reutilizan la resolucion actual de tarea, ruta, nombre de tramite e ID de tipo de tramite. Solo se modifica `MiApp.Repository` si una prueba demuestra una brecha real; todo valor sigue parametrizado con `DapperCrudEngine`/`QueryOptions`.

### D-10 — DI y HTTP permanecen neutrales

El controller conserva autenticacion, claims, versionado y traduccion HTTP. Las estrategias se registran en `GestorDocumentalServiceCollectionExtensions`; `Program.cs` no recibe registros concretos.

### D-11 — Compatibilidad y consumidores

Antes de endurecer V2 se inventarian consumidores. Los consumidores de Radicacion deben enviar contexto y direccion, y no inferir Workflow por IDs relacionados. Si un consumidor externo depende del fallback, se documenta como riesgo/migracion; no se restaura la ambiguedad en el backend.

### D-12 — Observabilidad y errores

Se reutilizan `TipologiasDocumentalesErrorCatalog` y su factory. Los logs incluyen `requestId`, usuario, contexto solicitado/resuelto, estrategia, fase, fuente, identificadores tecnicos permitidos, duracion, codigo y estado. Ningun `ex.Message` crudo se expone al cliente.

## Request Flow

```text
Controller
  -> servicio V1/V2
  -> coordinador de estrategias
     -> estrategia seleccionada exclusivamente por contexto
     -> valida parametros propios
     -> resuelve clave/direccion/provider
  -> repository existente
  -> deduplicacion y politica SCRUM-393
  -> AppResponses V1 o V2
```

## PR Composition Strategy

Strategy: `multi_repo_compatible_sequence`

Topology template: `dto-service-api-core`

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

El DTO publico no cambia inicialmente; el repositorio solo se incluye si aparece una brecha demostrada.

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Services | implementation | repo_build | none | unitarias de estrategias y compatibilidad |
| 2 | DocuArchi.Api | implementation | repo_build | MiApp.Services | DI y contrato/controller |
| 3 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Services, DocuArchi.Api | build, regresion, E2E y revision arquitectonica |

## Risks / Trade-offs

- Endurecer Radicacion V2 puede descubrir consumidores que dependian del fallback defectuoso; se mitiga con inventario y migracion documentada.
- Reutilizar resolucion Workflow para Gestion Respuesta podria confundir identidad con provider; se mitiga conservando contexto funcional en el resultado y pruebas explicitas.
- Los repos satelite estan actualmente sobre ramas de SCRUM-407; deben materializarse ramas limpias de SCRUM-408 antes de editar.
- El E2E live depende de JWT, API y fixtures MySQL reales; una precondicion faltante debe reportarse como bloqueo, no como exito.

## Rollback

Los cambios son aditivos en composicion y validacion V2. El rollback consiste en revertir los commits coordinados de estrategias/DI y restaurar el resolver previo; no requiere migracion de datos ni reversa de esquema.
