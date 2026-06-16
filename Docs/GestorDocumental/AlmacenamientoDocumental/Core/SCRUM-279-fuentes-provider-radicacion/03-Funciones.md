# Funciones

## IRadicacionExpedienteValueRepository.TryGetTrdHeredableAsync

Ruta:

```text
MiApp.Repository/Repositorio/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/Radicacion/IRadicacionExpedienteValueRepository.cs
```

Firma:

```csharp
Task<RadicacionTrdHerenciaResult> TryGetTrdHeredableAsync(
    long idExpediente,
    string defaultDbAlias);
```

Parametros:

- `idExpediente`: identificador de `expediente_archivo.ID_EXPEDIENTE`.
- `defaultDbAlias`: alias de conexion usado por `DapperCrudEngine`.

Consulta:

- Tabla: `expediente_archivo`.
- Filtro parametrizado: `ID_EXPEDIENTE`.
- Columnas TRD: area, serie, subserie y nombres asociados.

Resultados:

- `Found`: fila encontrada.
- `NotFound`: no existe fila para el expediente.
- `InvalidInput`: parametros invalidos.
- `TechnicalError`: fallo del motor de datos.

## IRadicacionDocumentoOrigenIndexRepository.TryGetTrdHeredableAsync

Ruta:

```text
MiApp.Repository/Repositorio/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/Radicacion/IRadicacionDocumentoOrigenIndexRepository.cs
```

Firma:

```csharp
Task<RadicacionTrdHerenciaResult> TryGetTrdHeredableAsync(
    string nombreGabineteOrigen,
    long idImagenOrigen,
    string defaultDbAlias);
```

Parametros:

- `nombreGabineteOrigen`: tabla fisica de gabinete origen.
- `idImagenOrigen`: valor parametrizado contra columna `ID`.
- `defaultDbAlias`: alias de conexion.

Validaciones:

- Nombre de gabinete requerido.
- Nombre de gabinete con patron `^[A-Za-z0-9_]+$`.
- `idImagenOrigen > 0`.
- Metadata fisica contiene `ID`.
- Metadata fisica contiene al menos una columna TRD heredable.

Columnas TRD permitidas:

- `ID_AREA`
- `NOMBREAREA`
- `ID_SERIE`
- `NOMBRESERIE`
- `ID_SUB_SERIE`
- `NOMBRESUBSERIE`

Columnas diagnosticas ignoradas como autoridad:

- `ID_TIPODOCUMENTO`
- `TIPODOCUMENTO`

## IRadicacionCabinetIndexSourceService.ResolveAsync

Ruta:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/Radicacion/IRadicacionCabinetIndexSourceService.cs
```

Firma:

```csharp
Task<RadicacionTrdHerenciaResult> ResolveAsync(
    CabinetIndexProviderExecutionContext context,
    string defaultDbAlias);
```

Parametros:

- `context`: contexto provider ya construido desde Storage Engine.
- `defaultDbAlias`: alias de conexion requerido por repositories.

Precedencia:

1. Si `StorageExpediente.IdExpediente > 0`, consulta expediente.
2. Si expediente retorna `Found`, no consulta documento origen.
3. Si expediente retorna `NotFound`, acumula warning y evalua documento origen.
4. Si documento origen no existe, retorna `NotFound` con `SourceName=seed_frontend`.

Payload especializado soportado para documento origen:

- `nombreGabineteOrigen` o `NombreGabineteOrigen`.
- `gabineteOrigen` o `GabineteOrigen`.
- `idImagenOrigen` o `IdImagenOrigen`.
- `idDocumentoOrigen` o `IdDocumentoOrigen`.

