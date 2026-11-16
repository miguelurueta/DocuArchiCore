# Esquema observado antes de implementar

Fuente: [levantamiento de sólo lectura](Evidencias/esquema-real.json), MySQL local 5.1.37-community, 16 de noviembre de 2026. Las doce tablas inspeccionadas usan InnoDB. No se ha creado ninguna migración ni cambiado configuración.

| Configuración | Tabla | Estado | Documentos observados | Con expediente |
|---|---|---|---:|---:|
| 67, entrante | rad_gestion | activa | 947 | 61 |
| 69, saliente | rad_gestionsaliente | activa | 436 | 0 |
| 74, 75, 76, 82 | tablas propias declaradas en la evidencia | inactivas | 0 | 0 |

Cada configuración observada tiene su tabla. Los datos inactivos ausentes no se declaran una prueba ejecutada; las exclusiones de SCRUM-492 no se heredan.

Las tablas documentales tienen PK por id_Radicado; Consecutivo_Rad no tiene índice único en ellas. El índice general tiene PK por id_registro_general_radicado y una clave única por plantilla/documento, sin unicidad del consecutivo. Resolver por consecutivo requiere detectar ambigüedad y contrastar índice, plantilla y fila. El primer intento de selección encontró muestras sin su entrada correspondiente de índice; se conservaron el impedimento y la posterior selección de identidades concordantes, sin reparar históricos.

Las dos tablas de relaciones tienen PK ID_RELACION y una clave única por plantilla padre, consecutivo padre, plantilla hijo y consecutivo hijo. Los IDs documentales no forman parte de esa clave y estas tablas no tienen FK documental. Antes de implementar remplaza se debe contrastar su consumidor de alta: actualizar varios vínculos al mismo padre puede violar la clave única. Una eventual consolidación debe limitarse al hijo completo y justificarse, sin cambiar vínculos ajenos.

El vínculo externo de expediente tiene PK propia, índice no único por RadicadoExterno y FK hacia expediente_archivo.ID_EXPEDIENTE. RadicadoExterno admite 40 caracteres, mientras los consecutivos documentales/indexados admiten 120 y el request actual valida hasta 60. La implementación debe detectar incompatibilidad antes de escribir y evitar truncados silenciosos; este hallazgo no autoriza cambiar el contrato público por conjetura. La tabla de vínculos no dispone de columnas plantilla/documento: requiere acreditar la unicidad de la identidad y controlar la cardinalidad existente bajo la transacción.

expediente_archivo tiene PK compuesta por ID_EXPEDIENTE/CODIGO_UNICO; no debe suponerse que cualquier ID aportado identifica una única fila sin comprobarlo. Sus FKs se mantienen activas. Los campos obligatorios y claves reales se conservan en el JSON de esquema.

El [probe del proveedor](Evidencias/proveedor-filas-coincidentes.json) cargó MySql.Data 9.5.0.0, el assembly usado por producción, y comprobó UseAffectedRows=false. La configuración efectiva cuenta coincidencias; no se ejecutó UPDATE para inferirla. La idempotencia real con cambios y sin cambios sigue pendiente de los fixtures autorizados. El lector de catálogo usa MySql.Data 6.9.12 compatible con Windows PowerShell y no se presenta como proveedor productivo.

Los cuatro [worktrees](Evidencias/checkouts-aislados.json) parten de las bases observadas de Models, Repository, Services y API. Se preservaron appsettings.Development.json y DocuArchi.Api.csproj.user ajenos, además del lock local de Abstractions. DTOs, Abstractions y React no recibieron cambios de implementación.
