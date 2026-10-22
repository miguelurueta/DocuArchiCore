# Contrato HTTP

SCRUM-429 · GET /api/gestion-expedientes/{idExpediente} · Implementación integrada en main con CI verificado; despliegue no certificado. El archivo y Jira siguen el flujo nativo.

`GET /api/gestion-expedientes/{idExpediente:int}` requiere JWT mediante `[Authorize]`. Usa claim `defaulalias` para la conexión y TraceIdentifier para correlación. No se agrega permiso por área/propietario. Response conserva `success`, `message`, `data`, `meta`, `errors`; DTO y casing no cambian.

| HTTP | Código / condición |
|---|---|
| 200 | OK, data con 31 propiedades |
| 400 | EXPEDIENTE_ID_INVALID o EXPEDIENTE_READ_FAILED |
| 404 | EXPEDIENTE_NOT_FOUND |
| 401 | Middleware JWT; no prometer envelope de negocio |

La fila interna reproduce los tipos persistidos; EstadoPublico nullable en fila detecta divergencia de esquema y su DTO int preserva cero. CodigoUnico mantiene el fallback histórico a cadena vacía, aunque el esquema inspeccionado es NOT NULL. Fechas y referencias nullable conservan null. NombreExpediente/CodigoUnico leen CODIGO_UNICO; alias lee ALEAS_EXPEDIENTE. Tipo usa RA, sin fallback a TIPO. Retenciones son leídas, no recalculadas.

| JSON exacto | DTO / fila | Tipo CLR / JSON | Fuente persistida o derivación | Nulo |
|---|---|---|---|---|
| `temaExpediente` | `TemaExpediente` | `string?` / string | `TEMA_EXPEDIENTE` | sí |
| `asuntoExpediente` | `AsuntoExpediente` | `string?` / string | `ASUNTO_EXPEDIENTE` | sí |
| `observacionExpediente` | `ObservacionExpediente` | `string?` / string | `OBSERVACION_EXPEDIENTE` | sí |
| `nombreSolicitante` | `NombreSolicitante` | `string?` / string | `NOMBRE_PERSONA_EXPEDIENTE` | sí |
| `identificacionSolicitante` | `IdentificacionSolicitante` | `string?` / string | `IDENTIFICACION_PERSONA_EXPEDIENTE` | sí |
| `paginasDigitalizadas` | `PaginasDigitalizadas` | `int` / integer | `NUMERO_DIGITALIZADO_CONTENIDO` | no |
| `documentosElectronicos` | `DocumentosElectronicos` | `int` / integer | `NUMERO_ELECTRONICO_CONTENIDO` | no |
| `idExpediente` | `IdExpediente` | `int` / integer | `ID_EXPEDIENTE` | no |
| `codigoUnico` | `CodigoUnico` | `string` / string | `CODIGO_UNICO` | no |
| `nombreExpediente` | `NombreExpediente` | `string?` / string | `CODIGO_UNICO` | sí |
| `aliasExpediente` | `AliasExpediente` | `string?` / string | `ALEAS_EXPEDIENTE` | sí |
| `estadoExpediente` | `EstadoExpediente` | `int` / integer | `ESTADO_EXPEDIENTE` | no |
| `estadoPublico` | `EstadoPublico` | `int` / integer | `Estado_Publico_Sub_Expediente` | no |
| `idTipoExpediente` | `IdTipoExpediente` | `int?` / integer | `RA_TIP_EXPE_ID_TIPO_EXPEDIENTE` | sí |
| `idTipoUnidadDocumental` | `IdTipoUnidadDocumental` | `int?` / integer | `ID_TIPO_UNIDAD_DOCUMENTAL` | sí |
| `idInstrumento` | `IdInstrumento` | `int?` / integer | `id_instrumento` | sí |
| `idCiclo` | `IdCiclo` | `int?` / integer | `Id_tipos_ciclo_archivo` | sí |
| `idFondo` | `IdFondo` | `int?` / integer | `ID_FONDO` | sí |
| `idOrganigrama` | `IdOrganigrama` | `int?` / integer | `areas_depart_radicacion: Codigo_Area → DISTINCT Registro_Organigrama_Id_Organigrama > 0; único` | sí |
| `idArea` | `IdArea` | `int?` / integer | `CODIGO_AREA_TRD` | sí |
| `idSerie` | `IdSerie` | `int?` / integer | `CODIGO_SERIE_TRD` | sí |
| `idSubSerie` | `IdSubSerie` | `int?` / integer | `CODIGO_SUB_SERIE_TRD` | sí |
| `fechaExtremaInicial` | `FechaExtremaInicial` | `DateTime?` / string (date-time) | `FECHA_EXTREMA_INICIAL` | sí |
| `fechaExtremaFinal` | `FechaExtremaFinal` | `DateTime?` / string (date-time) | `FECHA_EXTREMA_FINAL` | sí |
| `numeroFolios` | `NumeroFolios` | `int?` / integer | `NUMERO_FOLIOS_CONTENIDOS` | sí |
| `nombreResponsable` | `NombreResponsable` | `string?` / string | `NOMBRE_RESPONSABLE_EXPEDIENTE` | sí |
| `identificacionResponsable` | `IdentificacionResponsable` | `string?` / string | `IDENFICACION_RESPONSABLE_EXPEDIENTE` | sí |
| `idUnidadConservacion` | `IdUnidadConservacion` | `int?` / integer | `TIPO_UNIDAD_ID_TIPO` | sí |
| `fechaRetencionGestion` | `FechaRetencionGestion` | `DateTime?` / string (date-time) | `fecha_ret_gestion` | sí |
| `fechaRetencionCentral` | `FechaRetencionCentral` | `DateTime?` / string (date-time) | `fecha_ret_central` | sí |
| `rowVersion` | `RowVersion` | `string?` / string | `fecha_registro → codec; null si fecha ausente` | sí |

Ejemplo de éxito HTTP real con datos sintéticos:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "temaExpediente": "Tema uno",
    "asuntoExpediente": "Asunto dos",
    "observacionExpediente": "Observacion tres",
    "nombreSolicitante": "Solicitante sintetico",
    "identificacionSolicitante": "fixture-solicitante",
    "paginasDigitalizadas": 43,
    "documentosElectronicos": 47,
    "idExpediente": 648,
    "codigoUnico": "Lectura sintetica",
    "nombreExpediente": "Lectura sintetica",
    "aliasExpediente": "alias independiente",
    "estadoExpediente": 1,
    "estadoPublico": 2,
    "idTipoExpediente": 7,
    "idTipoUnidadDocumental": 11,
    "idInstrumento": 13,
    "idCiclo": 17,
    "idFondo": 19,
    "idOrganigrama": 53,
    "idArea": 23,
    "idSerie": 29,
    "idSubSerie": 31,
    "fechaExtremaInicial": "2025-02-03T00:00:00",
    "fechaExtremaFinal": "2025-08-09T00:00:00",
    "numeroFolios": 37,
    "nombreResponsable": "Responsable sintetico",
    "identificacionResponsable": "fixture-responsable",
    "idUnidadConservacion": 41,
    "fechaRetencionGestion": "2027-02-03T00:00:00",
    "fechaRetencionCentral": "2037-02-03T00:00:00",
    "rowVersion": "CN8uwCnQEQA"
  },
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "success",
    "RequestId": "0HNPG8V9TGIFL:00000001",
    "ResponseVersion": null,
    "RetryAfterMs": null,
    "Metadata": null
  },
  "errors": []
}
```

Ejemplo de fallo SQL real inducido únicamente en Docker (HTTP 400):

```json
{
  "success": false,
  "message": "EXPEDIENTE_READ_FAILED",
  "data": null,
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "error",
    "RequestId": "0HNPG8V9TGIFT:00000001",
    "ResponseVersion": null,
    "RetryAfterMs": null,
    "Metadata": {
      "Stage": "read",
      "Operation": "read-expediente",
      "TechnicalCode": "EXPEDIENTE_DETAIL_QUERY_FAILED",
      "TechnicalDetail": "No fue posible consultar los datos del expediente. Una columna requerida no está disponible en el esquema."
    }
  },
  "errors": [
    {
      "Code": "EXPEDIENTE_READ_FAILED",
      "UserMessage": "No fue posible consultar el expediente.",
      "RequestId": "0HNPG8V9TGIFT:00000001"
    }
  ]
}
```

[Captura íntegra de la ejecución](evidencias/implementacion/live-detail.json). No representa un registro de producción ni certifica despliegue.
