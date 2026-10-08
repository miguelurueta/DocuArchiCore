# Integración frontend

1. Invocar `resolve` con `contextCode`, `entityId` e `idTareaWf` cuando pueda requerirse contenido inicial.
2. Conservar `data.documentId`; `entityId` no lo sustituye.
3. Usar `templateDefinitionId` y `templateVersion` exactamente como llegan. No asumir `1` ni convertir `null` a `0`.
4. Enviar la pareja completa como `templateId`/`templateVersion`, o ambos `null` sólo si el contexto opera sin plantilla.
5. No enviar identidad como autoridad. `createdBy`/`updatedBy` están obsoletos.
6. Después de crear, reutilizar el `documentId` positivo para actualizar.
7. Tras guardar, recargar con el mismo `contextCode + entityId`; debe regresar `mode=existing` y el mismo documento.

El frontend debe mostrar `errors[].UserMessage` y puede correlacionar soporte con `meta.RequestId`. No debe mostrar `message` técnico ni inferir acciones a partir de IDs mágicos.

