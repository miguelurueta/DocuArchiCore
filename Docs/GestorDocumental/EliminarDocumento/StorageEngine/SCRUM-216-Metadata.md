# SCRUM-216 - Metadata

## Identificación
- Ticket: `SCRUM-216`
- Tema: Implementación validación elimina documento (restriction pipeline)
- Fecha: `2026-05-25`

## Repos impactados
- `DocuArchi.Api`
- `MiApp.Services`
- `MiApp.Repository`
- `MiApp.Models`
- `DocuArchiCore` (tests + openspec + docs)

## Estado funcional de esta fase
- Restriction pipeline: implementado.
- Resolución backend por `idAlmacen` (incluye validación de `NombreGabinete`): implementada.
- Contrato API delete:
  - Ruta base preservada: `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}`.
  - Query obligatoria implementada: `nombreGabinete`, `sourceModule`.
- Delete DB/FS transaccional: pendiente.
- OpenSpec change status: `isComplete=true` para `scrum-216-implementacion-validacion-elimina-docume`.

## Riesgos residuales
- Algunas reglas dependen de metadata legacy y pueden requerir afinación funcional con datos productivos.
- Política de bloqueo por workflow/expediente debe validarse contra reglas de negocio definitivas del dominio.
- Entorno local con bloqueo intermitente de compilación (`CS2012` sobre `MiApp.Models.dll`) puede impedir repetir `dotnet test` en caliente.
