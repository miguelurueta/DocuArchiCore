# Pruebas

## Comandos ejecutados

Build:

```powershell
dotnet build DocuArchiCore.sln --no-restore
```

Resultado:

```text
0 errores
```

Tests focales:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~Radicacion"
```

Resultado:

```text
100 superadas
0 fallidas
0 omitidas
```

## Cobertura agregada

- Expediente encontrado retorna TRD.
- Expediente no encontrado permite fallback a documento origen.
- Documento origen encontrado retorna TRD.
- Documento origen detecta `ID_TIPODOCUMENTO`/`TIPODOCUMENTO` y no los selecciona.
- Nombre de gabinete inseguro no ejecuta query.
- Metadata sin TRD falla controlado.
- `NotFound` y `TechnicalError` se diferencian.
- DI registra servicios y repositorios RADICACION en `AddStorageEngine`.

## DB real

No se toca DB real.

Las pruebas usan fakes de:

- `IDapperCrudEngine`
- `IStorageGabineteMetadataRepository`
- repositorios de fuentes

## E2E

No se ejecuta E2E en SCRUM-279 porque el cambio queda limitado a fuentes internas y no modifica API, controller, contrato HTTP ni flujo end-to-end de almacenamiento.

