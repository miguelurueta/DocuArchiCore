# Modelo de requerimientos

## Objetivo funcional
Evitar acumulación indefinida de archivos temporales de firma workflow sin cambiar el contrato de consumo del frontend.

## Actores
- Usuario autenticado workflow.
- Frontend que consume metadata y descarga binaria.
- API Workflow.
- Servicio de cleanup temporal.

## Precondiciones
- JWT con `IdUsuarioWorkflow` para descarga.
- Para metadata, JWT con `defaulaliaswf` e `IdUsuarioWorkflow`.
- Firma configurada en `usuario_workflow.Firma_Usuario`.

## Postcondiciones
- El archivo temporal queda disponible durante el TTL.
- El archivo se elimina por eviction o cleanup vencido.

## Reglas de negocio
- La URL temporal no es one-shot.
- El token queda asociado al `IdUsuarioWorkflow` del claim.
- El path absoluto no se expone al frontend.

## Flujos principales
1. Solicitar metadata.
2. Descargar firma.
3. Expirar token.
4. Eliminar archivo físico asociado.

## Flujos alternos
- Token inválido o vencido: `404`.
- Usuario distinto: `404`.
- Archivo ya eliminado: `404`.
- Cleanup encuentra firma vencida sin token en memoria: elimina archivo.

## Fuera de alcance
- Cambiar DTOs.
- Cambiar repositorios.
- Cambiar DI.
- Cambiar Swagger/OpenAPI funcional.
