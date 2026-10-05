# SCRUM-411 — Riesgos y compatibilidad

## Compatibilidad

No se cambian DTOs/Models ni contratos de upload, full-save, resolve o limpieza. `PublicUrl` permanece `null`; UID continúa como metadata.

## Riesgos

- Autorización v1 por empresa, no por vínculo/propietario: se acepta para imágenes pendientes entre upload y full-save.
- Bytes en memoria: acotado por límite vigente de upload de 5 MiB.
- MIME persistido inválido o UID duplicado: se bloquea con 500, nunca se degrada a octet-stream ni primera fila.
- ETag estable por UID: exige revalidación `private, no-cache` y no sustituye autorización.

## Rollback

Retirar controller y sus dos registros DI, revertir service/repository y documentación frontend. No hay migración, tabla, índice ni dato que revertir. Los contratos previos continúan funcionando durante el rollback.
