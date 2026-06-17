# Integracion Frontend RADICACION

Este documento es la guia tecnica especializada para que frontend use el provider `RADICACION` en almacenamiento documental.

Esta guia esta alineada con [SCRUM-250-Integracion-Frontend-AnexosRespuesta.md](../../../../Arquitectura-Final/SCRUM-250-Integracion-Frontend-AnexosRespuesta.md). SCRUM-250 explica el flujo general de upload temporal y anexos de respuesta; este documento explica el caso particular donde el request final activa `CabinetIndexSeed.ProviderKey=RADICACION`.

## Resumen Para Frontend

Frontend sigue haciendo el mismo flujo de SCRUM-250:

1. Inicializa upload temporal.
2. Sube chunks.
3. Completa upload temporal.
4. Ejecuta `POST /api/gestor-documental/almacenamiento`.

La diferencia esta solo en el paso 4: cuando el documento debe heredar indices desde RADICACION, el request final incluye `CabinetIndexSeed`.

```json
{
  "CabinetIndexSeed": {
    "SourceModule": "RADICACION",
    "ProviderKey": "RADICACION",
    "Version": "1.0.0",
    "Payload": {
      "ModoResolucion": "RespuestaRadicado"
    }
  },
  "CamposIndexacion": []
}
```

`CamposIndexacion=[]` es intencional en estos casos: indica que frontend delega al provider la construccion de campos del gabinete.

## Regla principal

El upload temporal no cambia. El provider solo participa en el request final:

```http
POST /api/gestor-documental/almacenamiento
```

El frontend puede enviar `CamposIndexacion=[]` cuando delega la indexacion al provider. Eso no significa que el gabinete no tenga campos: significa que el backend resolvera campos indexables desde RADICACION, expediente, TRD y reglas de ownership.

## Cuando Usar El Provider

| Caso frontend | Usar `CabinetIndexSeed` | Observacion |
|---|---:|---|
| Responder radicado interno y guardar anexo | Si | Enviar `Inventario.Radicado` y `AnexoRespuesta.IdRespuestaRadicado`. |
| Guardar documento asociado a radicado interno sin anexo | Si | Enviar `Inventario.Radicado`, sin `AnexoRespuesta.IdRespuestaRadicado`. |
| Integracion externa, por ejemplo SII | Si | Enviar `Payload.ProveedorExterno` y dato especializado como `RadicadoExterno` o `MatriculaSII`. |
| Almacenamiento manual tradicional | No | Enviar `CamposIndexacion` con los campos que el usuario/front capture. |
| Documento sin relacion RADICACION | No | Mantener contrato SCRUM-250 sin provider. |

## Campos Que Debe Enviar Frontend

| Bloque | Campo | Obligatorio en provider | Comentario |
|---|---|---:|---|
| Raiz | `NombreGabinete` | Si | Gabinete destino real, por ejemplo `CORRESPO` o `ESAL`. |
| Raiz | `RutaTemporalId` | Si | Sale del flujo de upload temporal SCRUM-250. |
| Raiz | `Documentos[].ArchivoTemporalId` | Si | Sale del flujo de upload temporal SCRUM-250. |
| Raiz | `CamposIndexacion` | Si | Puede ser `[]` si el provider resuelve indices. |
| `Inventario` | `Radicado` | Si para RADICACION | Radicado interno o externo base. |
| `Trd` | `IdTipoDocumento` | Si | Llena `ID_TIPODOCUMENTO`; pertenece al front/TRD. |
| `Trd` | `NombreTipoDocumento` | Si | Llena `TIPODOCUMENTO`; pertenece al front/TRD. |
| `CabinetIndexSeed` | `SourceModule` | Si | `RADICACION`. |
| `CabinetIndexSeed` | `ProviderKey` | Si | `RADICACION`. |
| `CabinetIndexSeed` | `Version` | Si | `1.0.0`. |
| `CabinetIndexSeed.Payload` | `ModoResolucion` | Recomendado | Orienta la estrategia, por ejemplo `RespuestaRadicado` o `RadicadoExterno`. |
| `AnexoRespuesta` | `IdRespuestaRadicado` | Solo si debe crear anexo | Si no viene, no se registra `ra_anexos_respuesta`. |
| `Expediente` | `IdClaseDocumento` | Segun regla documental | Necesario cuando la fuente RADICACION no trae clase. |

## Campos Que Frontend No Debe Enviar En Payload

Estos datos ya tienen bloque comun y no deben duplicarse dentro de `CabinetIndexSeed.Payload`:

| Dato | Bloque correcto |
|---|---|
| `IdRespuestaRadicado` | `AnexoRespuesta.IdRespuestaRadicado` |
| `IdTipoDocumento` | `Trd.IdTipoDocumento` |
| `NombreTipoDocumento` | `Trd.NombreTipoDocumento` |
| `IdExpediente` | `Expediente.IdExpediente`, si frontend realmente lo conoce |
| `IdTareaWorkflow` | `Workflow.IdTareaWorkflow` |
| `IdRutaWorkflow` | `Workflow.IdRutaWorkflow` |

`Payload` queda reservado para datos especializados del provider, por ejemplo `ProveedorExterno`, `RadicadoExterno`, `MatriculaSII` o un fallback de documento origen cuando aplique.

## Propiedad de datos

| Dato | Quien lo envia/resuelve | Regla |
|---|---|---|
| `CabinetIndexSeed.SourceModule` | Frontend | Debe ser `RADICACION`. |
| `CabinetIndexSeed.ProviderKey` | Frontend | Debe ser `RADICACION`. |
| `CabinetIndexSeed.Version` | Frontend | Semver compatible, actualmente `1.0.0`. |
| `CabinetIndexSeed.Payload` | Frontend | Solo parametros especializados del provider. |
| `Inventario.Radicado` | Frontend/integracion | Fuente comun del radicado interno o externo. |
| `Trd.IdTipoDocumento` | Frontend | Campo real `ID_TIPODOCUMENTO`; no lo inventa el provider. |
| `Trd.NombreTipoDocumento` | Frontend | Campo real `TIPODOCUMENTO`; se conserva desde TRD. |
| `Expediente.IdExpediente` | Opcional | Si no viene, el provider intenta ubicarlo por estrategias RADICACION. |
| `Expediente.IdClaseDocumento` | Frontend cuando regla lo exige | Necesario si la fuente RADICACION no trae clase y la regla documental la requiere. |
| `CamposIndexacion` | Frontend o provider | Puede ir vacio si se delega al provider. |
| Campos `VISIBLE=0` | Backend/provider | No se muestran en UI, pero existen y pueden ser indexables/persistibles. |

`Payload` no debe duplicar datos que ya existen en bloques comunes (`Inventario`, `Trd`, `Expediente`, `Workflow`, `AnexoRespuesta`). Ejemplos de datos que no deben copiarse a `Payload`: `IdRespuestaRadicado`, `IdTipoDocumento`, `NombreTipoDocumento`, `IdExpediente`, `IdTareaWorkflow`, `IdRutaWorkflow`.

## Contrato base

```json
{
  "CabinetIndexSeed": {
    "SourceModule": "RADICACION",
    "ProviderKey": "RADICACION",
    "Version": "1.0.0",
    "Payload": {
      "ModoResolucion": "RespuestaRadicado"
    }
  }
}
```

## Resultado Esperado En Backend

Cuando el provider resuelve correctamente:

| Resultado | Descripcion |
|---|---|
| `StorageContext.CabinetIndexResolution` | Trazabilidad de campos resueltos por provider. |
| `StorageContext.StorageEffectiveCamposIndexacion` | Campos finales que almacenamiento persiste. |
| Tabla dinamica del gabinete | Registro real en `CORRESPO`, `ESAL`, `CONTABIL` u otro gabinete destino. |
| `registro_producion_documental` | Registro inventario del documento almacenado. |
| `ra_anexos_respuesta` | Solo si se envio `AnexoRespuesta.IdRespuestaRadicado`. |

Los campos ocultos para UI (`VISIBLE=0`) pueden ser llenados por backend/provider si existen fisicamente en el gabinete. Frontend no debe mostrarlos como campos editables, pero tampoco debe asumir que no existen.

## CORRESPO interno con anexo

Uso: respuesta de radicado interno donde el documento final debe quedar en `CORRESPO` y registrarse como anexo de una respuesta.

Este es el caso mas cercano a SCRUM-250: hay upload temporal, almacenamiento final y registro como anexo. La diferencia es que `CamposIndexacion` queda vacio y el provider RADICACION resuelve los indices.

Semilla validada por E2E:

```json
{
  "NombreGabinete": "CORRESPO",
  "RutaTemporalId": "{{rutaTemporalId}}",
  "NombreDocumento": "Provider RADICACION CORRESPO interno",
  "RequestId": "radicacion-interno-{{rutaTemporalId}}",
  "Documentos": [
    {
      "IdDocumento": "15416",
      "ArchivoTemporalId": "{{archivoTemporalId}}",
      "NombreOriginal": "small.pdf",
      "Extension": ".pdf",
      "NumeroPaginas": 1
    }
  ],
  "CamposIndexacion": [],
  "Inventario": {
    "IdUsuarioGestion": 169,
    "IdEmpresa": 1,
    "Radicado": "2600466700021",
    "FechaElaboracion": "2026-04-20"
  },
  "Trd": {
    "IdArea": 45,
    "IdSerie": 11,
    "IdSubSerie": 0,
    "IdTipoDocumento": 43,
    "NombreTipoDocumento": "Comprobante De Egreso"
  },
  "CabinetIndexSeed": {
    "SourceModule": "RADICACION",
    "ProviderKey": "RADICACION",
    "Version": "1.0.0",
    "Payload": {
      "ModoResolucion": "RespuestaRadicado"
    }
  },
  "AnexoRespuesta": {
    "IdRespuestaRadicado": 672,
    "NombreArchivo": "small.pdf",
    "TipoAdjunto": "respuesta",
    "Observacion": "Anexo de respuesta almacenado con provider RADICACION"
  },
  "Expediente": {
    "IdClaseDocumento": 10,
    "ClaseDocumento": "DOCUMENTO DIGITALIZADO"
  },
  "NumeroPaginasDeclaradas": 1
}
```

Rastro E2E vigente:

| Elemento | Valor |
|---|---|
| Estrategia | `internal_radicado_plantilla` |
| Fuente final | `expediente_archivo` |
| Expediente | `ID_EXPEDIENTE=576`, `EXPEDIENTE=TUTELA-2026-06-17` |
| Documento | `CORRESPO.ID=9979` |
| Inventario | `registro_producion_documental.ID_REGISTRO_PRODUCION_DOCUMENTAL=23054` |
| Anexo | `ra_anexos_respuesta.id_anexo_respuesta=162` |

Campos de gabinete resueltos por provider/TRD en la corrida:

| Campo destino | Valor E2E | Fuente |
|---|---|---|
| `NUMERORADICA` | `2600466700021` | `Inventario.Radicado` |
| `ENLASE` | `2600466700021` | `Inventario.Radicado` |
| `EXPEDIENTE` | `TUTELA-2026-06-17` | `expediente_archivo` |
| `ID_EXPEDIENTE` | `576` | Provider RADICACION |
| `ID_TIPO_EXPEDIENTE` | `6` | `expediente_archivo` |
| `ID_TIPO_UNIDAD_DOCUMENTAL` | `1` | `expediente_archivo` |
| `ID_AREA` | `45` | `expediente_archivo`/TRD |
| `ID_SERIE` | `11` | `expediente_archivo`/TRD |
| `ID_SUB_SERIE` | `0` | `expediente_archivo`/TRD |
| `ID_TIPODOCUMENTO` | `43` | `Trd.IdTipoDocumento` |
| `TIPODOCUMENTO` | `Comprobante De Egreso` | `Trd.NombreTipoDocumento` |
| `ID_CLASE_DOCUMENTO` | `10` | `Expediente.IdClaseDocumento` |

## ESAL externo con ProviderSpecificExternalStrategy

Uso: integracion externa donde el radicado no sigue la ruta interna de plantilla y el provider debe aplicar una estrategia especifica del proveedor.

Frontend debe enviar indicios especializados del proveedor externo dentro de `Payload`. En la prueba vigente el caso se resolvio con `ProveedorExterno=SII` y `RadicadoExterno=S002189729`.

```json
{
  "NombreGabinete": "ESAL",
  "RutaTemporalId": "{{rutaTemporalId}}",
  "NombreDocumento": "Provider RADICACION externo ESAL",
  "RequestId": "radicacion-externo-{{rutaTemporalId}}",
  "Documentos": [
    {
      "IdDocumento": "15416",
      "ArchivoTemporalId": "{{archivoTemporalId}}",
      "NombreOriginal": "small.pdf",
      "Extension": ".pdf",
      "NumeroPaginas": 1
    }
  ],
  "CamposIndexacion": [],
  "Inventario": {
    "IdUsuarioGestion": 169,
    "IdEmpresa": 1,
    "Radicado": "S002189729",
    "FechaElaboracion": "2026-04-20"
  },
  "Trd": {
    "IdArea": 49,
    "IdSerie": 5,
    "IdSubSerie": 9,
    "IdTipoDocumento": 43,
    "NombreTipoDocumento": "Comprobante De Egreso"
  },
  "CabinetIndexSeed": {
    "SourceModule": "RADICACION",
    "ProviderKey": "RADICACION",
    "Version": "1.0.0",
    "Payload": {
      "ModoResolucion": "RadicadoExterno",
      "ProveedorExterno": "SII",
      "RadicadoExterno": "S002189729"
    }
  },
  "Expediente": {
    "IdClaseDocumento": 10,
    "ClaseDocumento": "DOCUMENTO DIGITALIZADO"
  },
  "NumeroPaginasDeclaradas": 1
}
```

Rastro E2E vigente:

| Elemento | Valor |
|---|---|
| Estrategia | `provider_specific_external` |
| Fuente final | `expediente_archivo` |
| Expediente | `ID_EXPEDIENTE=557`, `EXPEDIENTE=510812` |
| Documento | `ESAL.ID=5237` |
| Inventario | `registro_producion_documental.ID_REGISTRO_PRODUCION_DOCUMENTAL=23055` |
| Anexo | No se crea porque no se envio `AnexoRespuesta.IdRespuestaRadicado` |

Campos de gabinete resueltos en la corrida:

| Campo destino | Valor E2E | Fuente |
|---|---|---|
| `ENLASE` | `S002189729` | `Inventario.Radicado` / radicado externo |
| `EXPEDIENTE` | `510812` | `expediente_archivo` |
| `ID_EXPEDIENTE` | `557` | `ProviderSpecificExternalStrategy` |
| `ID_TIPO_EXPEDIENTE` | `9` | `expediente_archivo` |
| `ID_TIPO_UNIDAD_DOCUMENTAL` | `1` | `expediente_archivo` |
| `ID_AREA` | `49` | `expediente_archivo`/TRD |
| `ID_SERIE` | `5` | `expediente_archivo`/TRD |
| `ID_SUB_SERIE` | `9` | `expediente_archivo`/TRD |
| `ID_TIPODOCUMENTO` | `43` | `Trd.IdTipoDocumento` |
| `TIPODOCUMENTO` | `Comprobante De Egreso` | `Trd.NombreTipoDocumento` |
| `ID_CLASE_DOCUMENTO` | `10` | `Expediente.IdClaseDocumento` |

## Radicado-only sin IdRespuestaRadicado

Uso: almacenar desde un radicado conocido sin crear relacion de anexo de respuesta.

Reglas comprobadas:

- No se envia `StorageAnexoRespuesta.IdRespuestaRadicado`.
- No se envia `Expediente.IdExpediente`.
- `CamposIndexacion=[]`.
- El provider infiere expediente desde `Inventario.Radicado`.
- No se crea fila en `ra_anexos_respuesta`.

Rastro E2E:

| Elemento | Valor |
|---|---|
| Estrategia | `internal_radicado_plantilla` |
| Fuente final | `expediente_archivo` |
| Expediente | `ID_EXPEDIENTE=575`, `EXPEDIENTE=EGRESOS 2026 ABRIL` |
| Documento | `CONTABIL.ID=16183` |
| Inventario | `registro_producion_documental.ID_REGISTRO_PRODUCION_DOCUMENTAL=23053` |
| Anexo | No rows |

Contrato minimo del caso:

```json
{
  "NombreGabinete": "CONTABIL",
  "CamposIndexacion": [],
  "Inventario": {
    "Radicado": "2600466700019",
    "FechaElaboracion": "2026-04-20"
  },
  "Trd": {
    "IdTipoDocumento": 43,
    "NombreTipoDocumento": "Comprobante De Egreso"
  },
  "CabinetIndexSeed": {
    "SourceModule": "RADICACION",
    "ProviderKey": "RADICACION",
    "Version": "1.0.0",
    "Payload": {
      "ModoResolucion": "RespuestaRadicado"
    }
  },
  "Expediente": {
    "IdClaseDocumento": 10,
    "ClaseDocumento": "DOCUMENTO DIGITALIZADO"
  }
}
```

## Proveedor SII por matricula

Cuando la integracion externa conoce la matricula SII, puede enviarla en `Payload`.

```json
{
  "CabinetIndexSeed": {
    "SourceModule": "RADICACION",
    "ProviderKey": "RADICACION",
    "Version": "1.0.0",
    "Payload": {
      "ModoResolucion": "RadicadoExterno",
      "ProveedorExterno": "SII",
      "MatriculaSII": "123456"
    }
  }
}
```

`MatriculaSII` no debe subirse a la raiz del request. Si tambien existe `RadicadoExterno`, puede enviarse como fallback especializado.

## Flujo tradicional sin provider

Si el frontend no envia `CabinetIndexSeed`, almacenamiento mantiene el comportamiento tradicional. En ese caso, los campos que deban persistirse en el gabinete deben llegar por `CamposIndexacion` o por los bloques comunes existentes.

```json
{
  "NombreGabinete": "CORRESPO",
  "CamposIndexacion": [
    {
      "NombreCampo": "NUMERORADICA",
      "Valor": "2500466700035",
      "EsObligatorio": false
    },
    {
      "NombreCampo": "ENLASE",
      "Valor": "2500466700035",
      "EsObligatorio": false
    }
  ]
}
```

## Diagnostico de soporte

Para diagnosticar una corrida RADICACION se debe conservar:

| Dato | Donde verlo |
|---|---|
| `RequestId` | Request frontend y logs API. |
| Estrategia usada | Log `RADICACION expediente strategy resolved`. |
| Fuente final | Log `RADICACION source resolved`, campo `sourceName`. |
| Campos provider/effective | Logs `RADICACION provider built` y `CabinetIndex resuelto`. |
| Documento final | Tabla dinamica del gabinete (`CORRESPO`, `ESAL`, `CONTABIL`, etc.). |
| Inventario | `registro_producion_documental`. |
| Anexo | `ra_anexos_respuesta`, solo si se envio `AnexoRespuesta.IdRespuestaRadicado`. |

La regla de cierre para E2E es que el provider deje trazabilidad de estrategia/fuente y que exista registro real en la tabla dinamica del gabinete y en inventario. Si se espera anexo, debe existir tambien `ra_anexos_respuesta`.
