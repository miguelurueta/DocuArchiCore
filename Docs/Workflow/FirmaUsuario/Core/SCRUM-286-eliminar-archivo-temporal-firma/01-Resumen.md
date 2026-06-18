# SCRUM-286 - Eliminar archivo temporal firma workflow

## SCRUM
SCRUM-286

## Modulo
Workflow / FirmaUsuario

## Objetivo
Corregir el ciclo de vida físico de los archivos PNG creados por la firma temporal de usuario workflow.

## Repos impactados
- `MiApp.Services`: lifecycle de firma temporal y cleanup global.
- `DocuArchiCore`: pruebas, OpenSpec y documentación.

## Contratos afectados
No cambia el contrato HTTP. La URL temporal sigue siendo reutilizable durante el TTL de 15 minutos.

## Flujo funcional
1. El frontend solicita `GET /api/workflow/usuarios/firma-temporal`.
2. El service genera `signatures/firma_workflow_*.png`.
3. El service registra token en `IMemoryCache` con TTL y callback de eviction.
4. El frontend descarga con `GET /api/workflow/usuarios/firma-temporal/download/{token}`.
5. La descarga no borra el archivo inmediatamente.
6. La eviction del token o el cleanup global eliminan el archivo físico vencido.

## Validaciones
- El borrado solo aplica a archivos bajo `{TempRoot}/signatures`.
- El nombre debe iniciar por `firma_workflow_`.
- La extensión debe ser `.png`.
- No se borran carpetas, archivos externos, archivos no relacionados ni `replacement-versions`.

## Riesgos residuales
- Si el proceso termina antes de ejecutar callbacks de cache, el cleanup global cubre el caso en la siguiente ejecución programada.
