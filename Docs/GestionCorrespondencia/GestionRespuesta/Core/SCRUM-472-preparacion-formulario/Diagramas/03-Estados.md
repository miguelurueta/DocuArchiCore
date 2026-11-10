# Estados observables y condiciones reales

Son estados conceptuales observables, no un enum de UI implementado. No se dibuja éxito sin bloqueos: ComponerPreparacionAsync siempre añade un bloqueo de aprobación. La restricción de ruta :long puede rechazar una URL antes de esta frontera, normalmente como 404 del host. Cancelación no garantiza aborto del SQL en curso.

Convención: [code] es un tipo real resuelto con Roslyn; [external] es actor externo; [concept] es estado, dato o decisión conceptual. Los conceptos no son clases ni enums. Véase [convención y alcance](../08-Validacion-Documentacion.md).

```mermaid
flowchart TD
    concept_Solicitud["Solicitud GET [concept]"]
    concept_Binding["Binding y autenticación del host [concept]"]
    concept_Entrada["Validación IDs y claims [concept]"]
    concept_Acceso["Permiso e identidad y pertenencia [concept]"]
    concept_Contexto["Tarea, ruta y radicado [concept]"]
    concept_Lecturas["Lecturas y agregación [concept]"]
    concept_Rechazado["400 entrada inválida [concept]"]
    concept_Sesion["401 sesión requerida [concept]"]
    concept_Denegado["403 acceso denegado [concept]"]
    concept_Conflicto["409 contexto inconsistente [concept]"]
    concept_Fallo["500 lectura fallida [concept]"]
    concept_Cancelado["Cancelación cooperativa propagada [concept]"]
    concept_Bloqueado["200 bloqueado; puedeConfirmar false [concept]"]
    concept_Solicitud --> concept_Binding
    concept_Binding -->|JWT inválido| concept_Sesion
    concept_Binding -->|binding inválido| concept_Rechazado
    concept_Binding -->|válido| concept_Entrada
    concept_Entrada -->|inválida| concept_Rechazado
    concept_Entrada -->|válida| concept_Acceso
    concept_Acceso -->|denegado| concept_Denegado
    concept_Acceso -->|autorizado| concept_Contexto
    concept_Contexto -->|inconsistente| concept_Conflicto
    concept_Contexto -->|válido| concept_Lecturas
    concept_Lecturas -->|excepción técnica| concept_Fallo
    concept_Lecturas -->|token observado| concept_Cancelado
    concept_Lecturas -->|correctas| concept_Bloqueado
```

## Trazabilidad de fuentes

- `DocuArchi.Api` / `Infrastructure/Filters/PreparacionModelStateAttribute.cs`.
- `MiApp.Services` / `Service/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaService.cs`.

- `Preparar(respuestaId: long, tareaId: long, actor: ActorPreparacion, requestId: string, ct: CancellationToken = default): Task<AppResponses<PreparacionRespuestaDto?>>`.
- `ComponerPreparacionAsync(contexto: ContextoPreparacionRow, identidad: IdentidadPreparacionRow, actor: ActorPreparacion, requestId: string, ct: CancellationToken): Task<AppResponses<PreparacionRespuestaDto?>>`.
- `OnActionExecuting(context: ActionExecutingContext): void`.
