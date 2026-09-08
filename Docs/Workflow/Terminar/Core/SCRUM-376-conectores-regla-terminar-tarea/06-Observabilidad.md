# Observabilidad

El contrato conserva `sourceTable` y `mappingVersion` como trazabilidad segura del origen.
No se registran SQL, tokens, secretos, cuerpos documentales ni datos personales. La capa API
que consuma estos servicios deberá añadir `requestId`, `stage`, `durationMs`, `errorCode` y
`metaStatus` mediante el catálogo/factory vigente.
