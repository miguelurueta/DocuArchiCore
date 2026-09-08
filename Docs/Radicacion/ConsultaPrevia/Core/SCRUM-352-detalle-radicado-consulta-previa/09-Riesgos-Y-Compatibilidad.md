# Riesgos Y Compatibilidad

Compatibilidad:
- No se cambian endpoints de SCRUM-350 ni SCRUM-351.
- Se agrega endpoint compatible.
- DTOs existentes se mantienen.

Riesgos:
- `idTarea` se mantiene opcional interno porque no se confirmo columna estable en `rad_gestion`.
- `nombrePlantilla` conserva fallback `Plantilla {id}` porque la estructura actual no retorna nombre real de plantilla.

Mitigacion:
- E2E real valida radicado, campos visibles, campo oculto y negativos.
- Repository no acepta SQL desde frontend.
- Campos vienen de whitelist metadata.

Rollback:
- Revertir PRs en orden inverso: `DocuArchiCore`, `DocuArchi.Api`, `MiApp.Services`, `MiApp.Repository`, `MiApp.Models`, `MiApp.DTOs`.
- Al ser endpoint nuevo, el rollback no requiere migracion de datos.
- Si frontend ya consume la ruta, ocultar temporalmente la accion `detalle_radicado` mientras se revierte.

Confirmacion: no se migraron `GridView`, `UpdatePanel`, `Hidden`, `FindControl`, `__doPostBack`, estilos de scroll legacy ni SQL concatenado.
