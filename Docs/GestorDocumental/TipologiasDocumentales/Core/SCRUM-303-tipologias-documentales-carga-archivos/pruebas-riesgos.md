# SCRUM-303 - Pruebas y riesgos

## Pruebas

- Controller: valida `defaulalias`, retorno `OK` y retorno `BadRequest`.
- Service: valida parametros por contexto, contexto invalido, deduplicacion, ordenamiento y sanitizacion de errores.
- DI: valida registro scoped desde extension modular.
- Contrato: valida que el DTO no expone el identificador legacy.
- Repository: valida SQL canonico por inspeccion para `Id_Tipo_Doc_Series`, descripcion, joins y precedencia TRD.

## Riesgos residuales

- La equivalencia exacta entre legacy y nuevo endpoint depende de datos reales de `tipo_doc_series`, `ra_dig_tipos_docum_lista_chequeo` y `expediente_archivo`.
- El contexto `MIGRACION` reutiliza serie o subserie segun parametro recibido; si el frontend envia ambos, se prioriza subserie.
- La direccion entrante/saliente se infiere desde `tipoPlantillaTramite`; si no se envia, el servicio asume entrante.

## Evidencia esperada

- `dotnet build ../DocuArchi.Api/DocuArchi.Api.csproj --no-restore`
- `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter TipologiasDocumentales`
- `openspec.cmd validate scrum-303-implementacion-api-tipologias-documental --strict`
