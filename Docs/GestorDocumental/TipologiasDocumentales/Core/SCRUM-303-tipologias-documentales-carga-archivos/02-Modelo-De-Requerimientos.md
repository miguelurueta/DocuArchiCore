# SCRUM-303 - Modelo de requerimientos

## Objetivo funcional

Proveer una API unica para obtener las tipologias documentales que un usuario puede seleccionar al cargar archivos en distintos modulos del gestor documental.

## Actores

| Actor | Responsabilidad |
|---|---|
| Frontend de carga documental | Solicita la lista y muestra el selector de tipologias |
| Usuario autenticado | Selecciona la tipologia documental aplicable |
| API GestorDocumental | Valida claims y expone el contrato HTTP |
| Service TipologiasDocumentales | Valida contexto y decide consulta |
| Repository TipologiasDocumentales | Consulta tablas documentales |
| Base documental | Contiene `tipo_doc_series`, `ra_dig_tipos_docum_lista_chequeo` y `expediente_archivo` |

## Precondiciones

- El request llega autenticado por el middleware existente.
- El claim `defaulalias` existe y contiene el alias de base de datos.
- El frontend envia `contexto` en formato canonico.
- La base de datos contiene configuracion de TRD/tipologias compatible con el contexto solicitado.

## Postcondiciones

- El frontend recibe `AppResponses<List<ResponseDropdownDto>>`.
- El `Id` de cada opcion es estable y corresponde a `tipo_doc_series.Id_Tipo_Doc_Series`.
- No se entrega al cliente ningun identificador legacy de lista de chequeo.

## Reglas de negocio

| Regla | Descripcion |
|---|---|
| Identificador canonico | `Id` siempre es `tipo_doc_series.Id_Tipo_Doc_Series` |
| Descripcion canonica | `Descripcion` siempre es `tipo_doc_series.Descripcion_Documento` |
| Lista legacy | `ra_dig_tipos_docum_lista_chequeo` solo filtra aplicabilidad de tramite |
| Transversales TRD | `tipo_doc_trasversal = 1` se incluye en serie/subserie |
| Ordenamiento | La respuesta se ordena por `Descripcion` |
| Deduplicacion | Si una tipologia aparece mas de una vez, se conserva una sola opcion por `Id` |
| Migracion | Usa subserie si `idSubSerie` viene informado; si no, usa serie |
| Direccion tramite | Si `tipoPlantillaTramite` contiene `SALIENTE`, usa columna saliente; por defecto asume entrante |

## Contextos soportados

| Contexto | Parametro requerido | Consulta |
|---|---|---|
| `PRODUCCION` | `idExpediente` | Obtiene serie/subserie del expediente y consulta TRD |
| `RADICACION` | `idTipoTramite` | Filtra lista de chequeo por tramite entrante/saliente |
| `WORKFLOW` | `idTipoTramite` | Reutiliza logica de tramite para workflow |
| `TRD_SERIE` | `idSerie` | Consulta tipologias de serie y transversales |
| `TRD_SUBSERIE` | `idSubSerie` | Consulta tipologias de subserie y transversales |
| `MIGRACION` | `idSerie` o `idSubSerie` | Reutiliza logica TRD |

## Flujos principales

### Flujo TRD_SERIE

1. Frontend envia `contexto=TRD_SERIE&idSerie=10`.
2. Controller valida `defaulalias`.
3. Service valida contexto y `idSerie`.
4. Repository consulta `tipo_doc_series` por serie.
5. Service deduplica, ordena y responde.

### Flujo RADICACION

1. Frontend envia `contexto=RADICACION&idTipoTramite=5&tipoPlantillaTramite=RADICACION ENTRANTE`.
2. Service determina `esEntrante = true`.
3. Repository filtra `ra_dig_tipos_docum_lista_chequeo.tipo_doc_entrante_id_Tipo_Doc_Entrante`.
4. Repository une con `tipo_doc_series` y retorna `Id_Tipo_Doc_Series`.

### Flujo PRODUCCION

1. Frontend envia `contexto=PRODUCCION&idExpediente=100`.
2. Repository lee `CODIGO_SERIE_TRD` y `CODIGO_SUB_SERIE_TRD` desde `expediente_archivo`.
3. Si hay subserie, consulta subserie; si no, consulta serie.

## Flujos alternos

| Caso | Resultado |
|---|---|
| Falta `defaulalias` | `BadRequest` con respuesta de validacion de claims |
| Falta `contexto` | `TIPDOC-VAL-CONTEXT-REQUIRED` |
| Contexto no soportado | `TIPDOC-VAL-CONTEXT-INVALID` |
| Falta parametro requerido | `TIPDOC-VAL-PARAM-REQUIRED` |
| Sin datos | `success=true`, `message=Sin resultados`, `meta.Status=empty`, `data=[]` |
| Falla repository | `success=false`, error sanitizado `TIPDOC-DB-QUERY-FAILED` |

## Restricciones

- No introducir Entity Framework.
- No concatenar valores de usuario en SQL.
- No registrar servicios nuevos directamente en `Program.cs`.
- No exponer SQL, rutas locales, tokens, cookies, connection strings ni stack traces.
- No crear modelos nuevos si `ResponseDropdownDto` cubre el contrato.

## Criterios de aceptacion

- Endpoint compila y esta protegido con `[Authorize]`.
- Swagger lo clasifica bajo dominio `gestor-documental` por la ruta HTTP.
- Todos los contextos devuelven `Id_Tipo_Doc_Series`.
- `ID_TIPO_DOCUMENTAL_CHEQUEO` no aparece en respuesta publica.
- Hay pruebas de controller, service, DI, contrato y SQL por inspeccion.
- La excepcion a `DapperCrudEngine + QueryOptions` esta documentada.
