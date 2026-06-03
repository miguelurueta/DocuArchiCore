# SCRUM-249 Observabilidad

## Logs

Los logs deben incluir `requestId`, gabinete, documento, usuario, paginas, rutas temporales por pagina, hashes, tamanos, duracion y fase.

## Datos excluidos

No registrar bytes PDF, contenido PDF, tokens, credenciales ni rutas fisicas no confiables recibidas desde payload. `RutaTemporalId` y `ArchivoTemporalId` pueden registrarse como identificadores tecnicos, no como rutas fisicas.

## Correlacion

`requestId` se devuelve en response y se registra en auditoria para correlacionar controller, servicio, reemplazo fisico y logdocuarchi.
