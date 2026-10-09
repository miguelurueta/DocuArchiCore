# Funciones y flujo técnico

```text
[Cliente autenticado]
  |
  | GET Resolve(contextCode:string, entityId:long, idTareaWf:long,
  |             templateDefinitionId:long?, templateCode:string?,
  |             prefer:string?, cancellationToken:CancellationToken)
  v
[ResolveEditorDocumentController.Resolve]
  |-- ¿claim defaulalias válido? -- no --> 401
  |-- ¿request válido? ---------- no --> 400
  v
[IServiceResolveEditorDocument.ResolveAsync]
  |-- SolicitaPorContextCodeAsync(contextCode:string, defaultDbAlias:string)
  |-- CountActiveByContextAsync(contextDefinitionId:long, entityId:long, defaultDbAlias:string)
  |-- ¿documento existente y prefer=existing?
  |       sí --> SolicitaEditorDocumentByContextAsync(...) --> pareja persistida
  |       no
  v
[IServiceInitialContentEditor.GetInitialContentAsync]
  |-- GetDefinitionByIdAsync(...) o GetDefinitionByCodeAsync(...) o regla de contexto
  |-- GetVersionsByDefinitionIdAsync(templateDefinitionId:long, defaultDbAlias:string, ...)
  |-- selecciona versión activa y renderiza HTML
  |-- retorna EditorInitialContentResponseDto con ID + versión de esa selección
  v
[IServiceResolveEditorDocument.ResolveAsync]
  |-- ¿ID y versión positivos, y código no vacío? -- no --> 409
  |-- no vuelve a consultar por código
  v
[Respuesta]
  HTTP 200 AppResponses<EditorResolveDocumentResponseDto?>
  data.templateDefinitionId + data.templateVersion
```

Las firmas completas y retornos están en el inventario y en `Diagramas/diagram-contract.json`.

## Detalle de funciones relevantes

Cada función se describe con Firma, Parametros y Retorno exactos o referenciados al inventario.

### `ServiceInitialContentEditor.GetInitialContentAsync`

- Ruta: `MiApp.Services/Service/GestorDocumental/Editor/ServiceInitialContentEditor.cs`.
- Responsabilidad: seleccionar definición y versión, resolver tokens y devolver la identidad usada.
- Parámetros: `idTareaWf:long`, `contextCode:string`, `entityId:long`, `defaultDbAlias:string`, `templateDefinitionId:long?`, `templateCode:string?`.
- Errores: validación de contexto, plantilla, versión o tokens; excepción controlada.
- Dependencias: catálogos de contexto, plantillas, reglas, tokens y estructura de respuesta.
- Observabilidad: el consumidor superior agrega `requestId`; no registra HTML ni secretos.
- Pruebas: `ServiceInitialContentEditorTests`.

### `ServiceResolveEditorDocument.ResolveAsync`

- Ruta: `MiApp.Services/Service/GestorDocumental/Editor/ServiceResolveEditorDocument.cs`.
- Responsabilidad: decidir initial/existing, validar la pareja y construir el DTO público.
- Parámetros: firma exacta declarada en el inventario.
- Errores: 400 funcional por request y 409 por resolución incoherente.
- Dependencias: repositorios de contexto/documento/plantilla e `IServiceInitialContentEditor`.
- Observabilidad: propaga `requestId` sanitizado en `meta`.
- Pruebas: `ServiceResolveEditorDocumentContractTests`.
