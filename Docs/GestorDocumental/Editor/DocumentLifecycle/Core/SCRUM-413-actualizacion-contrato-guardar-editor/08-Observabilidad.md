# Observabilidad

`ServiceFullSaveEditorDocument` registra eventos estructurados sin payload documental.

Campos permitidos: `requestId`, `usuarioId`, `stage`, `errorCode`, `documentId`, `contextCode` y `entityId` cuando son aptos para diagnóstico. Fases implementadas: `Validate`, `ResolveContext`, `LoadExisting`, `SaveDocument`, `SaveContext`, `SyncImages` y `Commit`.

Cada error de API contiene:

- `errors[].Code`: código funcional estable.
- `errors[].UserMessage`: mensaje seguro.
- `meta.Status`: categoría operativa.
- `meta.RequestId`: correlación de la solicitud.

