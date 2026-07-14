# SCRUM-331 - Politica configurable de paginas por carpeta

## Objetivo

Hacer configurable el maximo de paginas acumuladas por carpeta fisica en StorageEngine sin romper paridad legacy. La regla sigue usando `NUMPAG_CARP` como paginas acumuladas de la carpeta activa; no se cambia a conteo de archivos ni documentos.

## Decision

- Default tecnico/legacy sin configuracion: `MaxPaginasPorCarpeta = 230`.
- Valor operativo recomendado en `appsettings`: `MaxPaginasPorCarpeta = 700`.
- Carpeta maxima: `MaxNumeroCarpeta = 99999`.
- Warning operativo desde: `WarnNumeroCarpetaDesde = 90000`.

La condicion conserva el operador legacy `>`: si `NUMPAG_CARP + paginasDocumento` es exactamente igual al maximo, no rota. Solo rota cuando supera el maximo.

## Riesgo operativo

Las carpetas fisicas usan formato de cinco digitos (`00001` a `99999`). Con 230 paginas por carpeta el limite teorico por disco/gabinete es 22.999.770 paginas; con 700 paginas sube a 69.999.300 paginas. El guardrail evita devolver carpeta `100000`.

## Trazabilidad

- Jira: `SCRUM-331`.
- OpenSpec: `openspec/changes/scrum-331-actualizacion-almacenamiento-politica-pa`.
- Documentacion vigente actualizada: `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-189-Auditoria-Codigo-StorageEngine.md`.
