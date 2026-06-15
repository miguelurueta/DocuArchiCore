# Contratos

## Contrato Publico

Ruta:

```text
MiApp.DTOs/DTOs/GestorDocumental/AlmacenamientoDocumental/AlmacenarDocumentoRequest.cs
```

Campos relevantes:

```text
CamposIndexacion
Trd
CabinetIndexSeed
```

## CabinetIndexSeed

Ruta:

```text
MiApp.DTOs/DTOs/GestorDocumental/AlmacenamientoDocumental/CabinetIndexSeedEnvelope.cs
```

Shape:

```json
{
  "SourceModule": "RADICACION",
  "ProviderKey": "RADICACION",
  "Version": "1.0.0",
  "Payload": {
    "ModoResolucion": "RespuestaRadicado",
    "IdDocumentoOrigen": 456
  }
}
```

Reglas:

- Es opcional.
- `ProviderKey` es obligatorio cuando se envia seed.
- `Version` debe ser semver estricto.
- `Payload` debe ser objeto JSON.
- `Payload` solo contiene datos especializados.
- `Payload` no debe duplicar datos comunes del request.

## Trd

Ruta:

```text
MiApp.DTOs/DTOs/GestorDocumental/AlmacenamientoDocumental/TrdStorageDto.cs
```

Shape:

```json
{
  "IdArea": 1,
  "IdSerie": 2,
  "IdSubSerie": 3,
  "IdTipoDocumento": 4,
  "NombreArea": "AREA",
  "NombreSerie": "SERIE",
  "NombreSubSerie": "SUBSERIE",
  "NombreTipoDocumento": "TIPO DOCUMENTAL"
}
```

## Ownership RADICACION

Frontend-owned:

```text
IdTipoDocumento
NombreTipoDocumento
ID_TIPODOCUMENTO
TIPODOCUMENTO
```

Provider-owned condicional posterior:

```text
IdArea
IdSerie
IdSubSerie
NombreArea
NombreSerie
NombreSubSerie
ID_AREA
ID_SERIE
ID_SUB_SERIE
NOMBREAREA
NOMBRESERIE
NOMBRESUBSERIE
```

## Payload Prohibido

No se debe enviar en `CabinetIndexSeed.Payload`:

```text
IdRespuestaRadicado
IdTareaWorkflow
IdRutaWorkflow
IdExpediente
IdTipoDocumento
NombreTipoDocumento
IdArea
IdSerie
IdSubSerie
NombreArea
NombreSerie
NombreSubSerie
```

## Contrato Interno

Rutas:

```text
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Input/StorageCabinetIndexSeedModel.cs
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Input/StorageTrdInputModel.cs
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Core/StorageContext.cs
```

Transporte interno:

```text
AlmacenarDocumentoCommand.StorageTrd
AlmacenarDocumentoCommand.StorageCabinetIndexSeed
StorageContext.StorageCabinetIndexSeed
StorageContext.CabinetIndexProviderContext
StorageContext.CabinetIndexResolution
StorageContext.StorageEffectiveCamposIndexacion
```

## Compatibilidad

El contrato no obliga a enviar `CabinetIndexSeed`. Los requests existentes sin provider deben seguir funcionando con `CamposIndexacion`.
