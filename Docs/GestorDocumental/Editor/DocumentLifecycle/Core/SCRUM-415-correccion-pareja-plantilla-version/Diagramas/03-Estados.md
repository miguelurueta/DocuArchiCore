# Estados de la pareja

Convención: `[CODE]` validación implementada; `[EXTERNAL]` no aplica en este diagrama; `[CONCEPT]` estado de negocio.

```mermaid
stateDiagram-v2
    [*] --> Seleccionada
    state "[CONCEPT] Seleccionada" as Seleccionada
    state "[CODE] IsValidTemplatePair" as Validacion
    state "[CONCEPT] Resolve200" as Resolve200
    state "[CONCEPT] Conflicto409" as Conflicto409
    Seleccionada --> Validacion
    Validacion --> Resolve200: ID y versión positivos
    Validacion --> Conflicto409: parcial o no positiva
    Resolve200 --> [*]
    Conflicto409 --> [*]
```

Trazabilidad: `ServiceResolveEditorDocument.IsValidTemplatePair` y `EditorDocumentErrorCatalog.TemplateResolutionInvalid`.
