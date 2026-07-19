# Riesgos Y Compatibilidad

## Compatibilidad

El cambio es compatible hacia atras:

- No cambia controller.
- No cambia DTO publico.
- No cambia JSON esperado por frontend.
- No cambia `AppResponses<T>`.
- No obliga al frontend a enviar `Expediente`.

## Riesgos

- Si `StorageTrd.IdTipoDocumento` no corresponde a una clase documental valida en datos legacy, el fallback puede completar un valor funcionalmente incorrecto. El E2E valida el caso real `IdTipoDocumento=70`.
- Hoy `WORKFLOW` no tiene provider propio; usa estrategia interna dentro de `RADICACION`.
- La prueba E2E muta almacenamiento real y debe ejecutarse en ambiente controlado.

## Rollback

Rollback tecnico:

- Revertir el fallback en `AlmacenarDocumentoUseCase`.
- Revertir la regla expediente-only en `ExpedienteUnidadLegacyService`.

Rollback funcional:

- El cliente podria volver a enviar `StorageExpediente.IdClaseDocumento`, pero no es recomendado porque traslada al frontend una regla de backend.
