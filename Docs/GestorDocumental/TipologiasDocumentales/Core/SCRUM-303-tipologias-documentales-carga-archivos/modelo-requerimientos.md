# SCRUM-303 - Modelo de requerimientos

## Objetivo

Implementar una API estandar para listar tipologias documentales aplicables a carga de archivos en los modulos de gestor documental.

## Contextos soportados

| Contexto | Parametro requerido | Origen funcional |
| --- | --- | --- |
| `PRODUCCION` | `idExpediente` | Expediente de produccion documental |
| `RADICACION` | `idTipoTramite` | Tramite de radicacion entrante o saliente |
| `WORKFLOW` | `idTipoTramite` | Tramite en flujo de trabajo |
| `TRD_SERIE` | `idSerie` | Serie TRD |
| `TRD_SUBSERIE` | `idSubSerie` | Subserie TRD |
| `MIGRACION` | `idSerie` o `idSubSerie` | Carga de migracion |

## Reglas

- El contrato publico siempre devuelve `Id = tipo_doc_series.Id_Tipo_Doc_Series`.
- La descripcion siempre corresponde a `tipo_doc_series.Descripcion_Documento`.
- `ID_TIPO_DOCUMENTAL_CHEQUEO` no se expone ni se transforma en `Id`.
- `ra_dig_tipos_docum_lista_chequeo` solo filtra aplicabilidad de tramite.
- Los contextos `TRD_SERIE` y `TRD_SUBSERIE` incluyen tipologias transversales con precedencia SQL explicita mediante parentesis.
- El claim `defaulalias` es obligatorio. `usuarioid` es opcional y se registra como trazabilidad.

## Respuesta esperada

La API retorna `AppResponses<List<ResponseDropdownDto>>` con `data` ordenado por `Descripcion`, sin duplicados por `Id`.
