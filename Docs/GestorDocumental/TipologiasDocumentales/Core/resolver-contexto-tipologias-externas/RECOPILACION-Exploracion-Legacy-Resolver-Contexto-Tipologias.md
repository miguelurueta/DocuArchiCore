# Recopilacion tecnica - Resolver de contexto para tipologias externas

## Proposito

Este documento consolida la exploracion realizada sobre el repo nuevo y el repo antiguo para definir como debe resolverse `idTipoTramite` cuando el tramite no nace en plantilla de radicacion. Sirve como insumo obligatorio para implementar el resolver de contexto de tipologias documentales.

## Problema funcional

Hay tramites externos o integraciones que no quedan registrados en la plantilla de radicacion. En esos casos, exigir `idTipoTramite` desde radicacion genera falsos negativos: el endpoint de tipologias no sabe que tipologias devolver, aunque el workflow o el expediente si tienen informacion suficiente para resolver el contexto documental.

La solucion legacy no dependia solamente de plantilla. El sistema antiguo tenia rutas alternativas:

- Resolver tramite desde workflow.
- Resolver tramite externo por `tipo_doc_entrante.nombre_tramite` y `tipo_tramite = 2`.
- Resolver expediente por radicado externo.
- Resolver expediente por cache SII.
- Auto registrar o vincular expediente antes de consultar estructura documental.

## Repo nuevo revisado

### Controller de respuesta por tarea

Archivo revisado:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\GestionCorrespondencia\GestionRespuesta\SolicitaEstructuraRespuestaIdTareaController.cs
```

Hallazgo:

- El controller recibe solo `idTareaWf`.
- Lee claim `defaulalias`.
- Llama al service con `idTareaWf` y alias.
- No recibe ni resuelve `idTipoTramite`.

Conclusion:

Este controller no es fuente confiable para `idTipoTramite`. Puede ayudar a ubicar respuesta/radicado por tarea, pero no resuelve el tipo de tramite.

### Service y repository de respuesta

Archivos revisados:

```text
MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/Core/ServiceSolicitaEstructuraRespuesta.cs
MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/Core/SolicitaEstructuraRespuestaIdTareaRepository.cs
```

Tablas:

| Tabla | Uso |
|---|---|
| `ra_respuesta_radicado` | Consulta respuesta por `ID_TAREA_WF` |
| `ra_respuesta_radicado` | Fallback por `RADICADO` para actualizar `ID_TAREA_WF` cuando esta vacio |

Campos observados:

- `ID_RESPUESTA_RADICADO`
- `ID_REMIT_DEST_INT`
- `ID_AREA`
- `RADICADO`
- `ID_RUTA_WF`
- `ID_TAREA_WF`
- `TRAMITE_DOCUMENTO`
- `TipoRadicado`
- `IdTipoRadicado`

Conclusion:

`IdTipoRadicado` no es `idTipoTramite`. `TRAMITE_DOCUMENTO` es texto o clasificador, no el ID canonico `tipo_doc_entrante.id_Tipo_Doc_Entrante`.

### Provider RADICACION moderno

Archivos/documentos revisados:

```text
MiApp.Repository/Repositorio/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/Radicacion/IRadicacionLegacySourceRepository.cs
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/Radicacion/IRadicacionCabinetIndexSourceService.cs
Docs/GestorDocumental/AlmacenamientoDocumental/Core/ProviderRadicacion/SCRUM-282-integracion-provider-radicacion/README.md
```

Estrategias ya existentes:

| Estrategia | Fuente |
|---|---|
| Radicado interno por plantilla | `ra_registro_general_radicacion` -> `Nombre_plantilla_radicado` -> tabla plantilla |
| Radicado externo por expediente | `ra_relacion_radicado_externo_expediente` |
| SII por cache | `ra_sii_cache_exepediente` |
| Workflow copia produccion | `ra_rel_copia_wf_produccion` |
| Documento respuesta | `ra_respuesta_radicado` |

Conclusion:

El repo nuevo ya tiene parte de la inteligencia para externos en almacenamiento. La implementacion de tipologias debe reutilizar ese conocimiento o alinearse con esas fuentes, no crear una logica divergente.

## Repo antiguo revisado

Raiz revisada:

```text
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\
```

### Resolucion del campo de tramite en ruta

Archivo:

```text
workflow\Class_configuracion_listado_ruta.vb
```

Metodo:

```text
SolicitaNombreCampoTramiteRuta
```

Consulta legacy:

```sql
SELECT Nombre_Campo
FROM configuracion_listado_ruta
WHERE campo_tramite = 1
  AND Rutas_Workflow_id_Ruta = @idRuta
```

Retorno:

- `nombre_campo_tramite`

Error legacy relevante:

```text
Imposible encontrar el campo que actua como registro del tramite en la ruta, contacte a su administrador
```

Interpretacion:

La ruta workflow define cual columna dinamica contiene el tramite. No se debe asumir que la columna siempre se llama igual.

### Lectura del tramite desde tabla dinamica workflow

Archivo:

```text
workflow\Class_DAT_ADIC_TAR.vb
```

Metodo:

```text
SolicitaTramiteFlujoWorkflow
```

Consulta legacy:

```sql
SELECT {nombre_campo_tramite}, FLUJO_TRABAJO_WF
FROM dat_adic_tar{nombre_ruta}
WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA = @idTareaWorkflow
```

Retornos:

- `tramite`
- `estado_flujo`

Interpretacion:

El valor retornado en `{nombre_campo_tramite}` es el nombre textual del tramite que luego se cruza con `tipo_doc_entrante`.

Riesgo:

`dat_adic_tar{nombre_ruta}` es una tabla dinamica. En el nuevo repo debe validarse estrictamente `nombreRutaWorkflow` antes de armar SQL.

### Conversion de nombre de tramite a idTipoTramite

Archivo:

```text
radicador\Class_tipo_doc_entrante.vb
```

Metodo normal:

```text
RetornaIdTipoTramitePorNombreTipo
```

Consulta legacy:

```sql
SELECT id_Tipo_Doc_Entrante
FROM tipo_doc_entrante
WHERE Descripcion_Doc = @nombreTipoTramite
```

Retorno:

- `id_tipo_tramite`

Interpretacion:

Este es el camino normal para tramites provenientes del texto de workflow.

### Conversion de tramite externo/SII

Archivo:

```text
radicador\Class_tipo_doc_entrante.vb
```

Metodo:

```text
Solicita_identificacion_tipo_documento_entrante_externo_nombre
```

Consulta legacy:

```sql
SELECT id_Tipo_Doc_Entrante
FROM tipo_doc_entrante
WHERE nombre_tramite = @nombreTramite
  AND tipo_tramite = 2
```

Interpretacion:

`tipo_tramite = 2` es una marca de tramite externo. No es el ID del tramite. El ID real sigue siendo `id_Tipo_Doc_Entrante`.

### Gabinete para tramite externo/SII

Archivo:

```text
radicador\Class_tipo_doc_entrante.vb
```

Metodos:

```text
Solicita_nombre_gabinete_sii(nombre_tramite)
Solicita_nombre_gabinete_sii(id_Tipo_Doc_Entrante)
Solicita_nombre_gabinete_tramite(nombre_tramite, id_plantilla_radicado)
```

Consultas relevantes:

```sql
SELECT nombre_gabinete_workflow
FROM tipo_doc_entrante
WHERE nombre_tramite = @nombreTramite
  AND tipo_tramite = 2
```

```sql
SELECT nombre_gabinete_workflow
FROM tipo_doc_entrante
WHERE id_Tipo_Doc_Entrante = @idTipoDocEntrante
  AND tipo_tramite = 2
```

```sql
SELECT nombre_gabinete_workflow
FROM tipo_doc_entrante
WHERE Descripcion_Doc = @nombreTramite
  AND system_plantilla_radicado_id_plantilla = @idPlantillaRadicado
```

Interpretacion:

El legado diferencia claramente el tramite externo del tramite ligado a plantilla.

### Integracion que adjunta documentos

Archivo:

```text
ServiciosIntegracion\ClassAdjuntaDocumentoServicioIntegracion.vb
```

Metodo:

```text
ActivaAdjuntaDocumentoServicioIntegracion
```

Flujo observado:

```text
1. Valida permiso para adjuntar desde servicios de integracion.
2. Valida tarea workflow.
3. Solicita NombreCampoTramite con IdRuta.
4. Solicita TramiteTarea desde dat_adic_tar{NombreRutaWorkflow}.
5. Convierte TramiteTarea a IdTramite con RetornaIdTipoTramitePorNombreTipo.
6. Solicita estructura del tramite con SolicitaEstructuraTramite.
7. Solicita estructura del servicio integracion con Id_ser_servicioIntegracion.
```

Conclusion:

El flujo de integracion confirma que el tramite puede salir de workflow y no de plantilla de radicacion.

### Estructura completa del tramite

Archivo:

```text
radicador\Class_tipo_doc_entrante.vb
```

Metodo:

```text
SolicitaEstructuraTramite
```

Tabla:

```text
tipo_doc_entrante
```

Campos relevantes observados:

- `id_Tipo_Doc_Entrante`
- `Descripcion_Doc`
- `system_plantilla_radicado_id_plantilla`
- `nombre_gabinete_workflow`
- `nombre_tramite`
- `tipo_tramite`
- `ra_auto_registro_expediente_id_auto_registro`
- `util_Estado_Crea_ExpedienteSII`
- `util_Estado_Multiple_expedienteSII`
- `Id_ser_servicioIntegracion`

Interpretacion:

El registro de `tipo_doc_entrante` es el pivote funcional: define gabinete, integracion, auto registro y comportamiento SII.

### Lista de chequeo y tipologias por tramite

Archivo:

```text
radicador\ra_dig_tipos_docum_lista_chequeo.vb
```

Metodo SII secundario:

```text
SolicitaListaTiposExpedienteSegundarioSii
```

Consulta:

```sql
SELECT tipo_doc_series_Id_Tipo_Doc_Series
FROM ra_dig_tipos_docum_lista_chequeo
WHERE tipo_doc_entrante_id_Tipo_Doc_Entrante = @idTipoTramite
  AND UtilExpedienteRelacionado = 1
```

Metodos default:

```text
Solicita_id_lista_chequeo_default_radicado
Solicita_id_lista_chequeo_default_respuesta
Solicita_id_tipologia_lista_chequeo_rotulo_radicado
```

Consultas relevantes:

```sql
SELECT ID_TIPO_DOCUMENTAL_CHEQUEO
FROM ra_dig_tipos_docum_lista_chequeo
WHERE tipo_doc_entrante_id_Tipo_Doc_Entrante = @idTipoTramite
  AND DEFAULT_DOC_RADICADO = 1
```

```sql
SELECT ID_TIPO_DOCUMENTAL_CHEQUEO
FROM ra_dig_tipos_docum_lista_chequeo
WHERE tipo_doc_entrante_id_Tipo_Doc_Entrante = @idTipoTramite
  AND DEFAULT_DOC_RESPUESTA = 1
```

```sql
SELECT tipo_doc_series_Id_Tipo_Doc_Series
FROM ra_dig_tipos_docum_lista_chequeo
WHERE tipo_doc_entrante_id_Tipo_Doc_Entrante = @idTipoTramite
  AND TIPO_CAMPO_RADICADO = 1
```

Interpretacion:

Para dropdown de tipologias debe usarse `tipo_doc_series_Id_Tipo_Doc_Series` hacia `tipo_doc_series.Id_Tipo_Doc_Series`, no `ID_TIPO_DOCUMENTAL_CHEQUEO` como ID publico.

### Relacion radicado externo-expediente

Archivo:

```text
Gestion\ClassRaRelacionRadicadoExternoExpediente.vb
```

Metodos:

```text
RegistraValidaRelacionExpedienteRadicadoExterno
RegistraRelacionExpedienteRadicadoExterno
SolicitaExpedienteRadicadoExterno
```

Tabla:

```text
ra_relacion_radicado_externo_expediente
```

Consulta:

```sql
SELECT expediente_archivo_ID_EXPEDIENTE
FROM ra_relacion_radicado_externo_expediente
WHERE RadicadoExterno = @radicadoExterno
```

Insercion:

```sql
INSERT INTO ra_relacion_radicado_externo_expediente
    (expediente_archivo_ID_EXPEDIENTE, RadicadoExterno, FechaRegistro)
VALUES
    (@idExpediente, @radicadoExterno, @fechaRegistro)
```

Interpretacion:

Si existe esta relacion, el nuevo endpoint puede resolver por expediente y consultar contexto `produccion-expediente`, aun sin `idTipoTramite`.

### Auto registro/vinculacion de expediente

Archivo:

```text
Gestion\ClassGaExpediente.vb
```

Metodos relevantes:

```text
AutoRegistraExpedienteTramite
Auto_vincula_documentos_a_expediente_estructura
Auto_vincula_documentos_seleccionado_a_expediente
CreaExpedienteIntegracionSII
```

Flujo `Auto_vincula_documentos_a_expediente_estructura`:

```text
1. Obtiene codigo/radicado asociado a tarea workflow.
2. Obtiene campo tramite de la ruta.
3. Lee valor del tramite desde dat_adic_tar{ruta}.
4. Resuelve id_tipo_doc_entrante por nombre.
5. Si no existe, retorna error funcional y no continua.
6. Resuelve nivel padre si aplica.
7. Llama AutoRegistraExpedienteTramite.
```

Flujo `CreaExpedienteIntegracionSII`:

```text
1. Recibe IdTramite.
2. Carga SolicitaEstructuraTramite.
3. Obtiene imagenes workflow por gabinete SII.
4. Usa RADICADO_SII, COD_BARRA_SII, MATRICULA_SII y PROPONENTE_SII.
5. Si util_Estado_Multiple_expedienteSII = 1, consulta tipos secundarios.
6. Crea/auto registra expediente.
7. Registra cache SII con IdExpediente, Matricula y NombreGabinete.
```

Interpretacion:

El sistema viejo no esperaba que todo viniera de radicacion. Usaba workflow e integracion para llegar al tramite o al expediente.

## Modelo de resolucion recomendado para el repo nuevo

### Orden de resolucion

```text
1. idTipoTramite explicito.
2. Workflow: idTareaWf + idRutaWf + nombreRutaWorkflow.
3. Externo por nombre_tramite y tipo_tramite = 2.
4. Radicado externo por ra_relacion_radicado_externo_expediente.
5. SII por ra_sii_cache_exepediente.
6. idExpediente explicito.
7. Error funcional si no se resuelve.
```

### Contextos finales posibles

| Condicion | Contexto final | FuenteResolucion |
|---|---|---|
| `idTipoTramite > 0` | `radicacion-tramite` o `workflow-tramite` | `explicit-idTipoTramite` |
| Workflow resuelve tramite | `workflow-tramite` | `workflow-dat-adic-tar` |
| Externo resuelve tramite | `workflow-tramite` o `radicacion-tramite` | `tipo-doc-entrante-externo` |
| Radicado externo resuelve expediente | `produccion-expediente` | `radicado-externo-expediente` |
| Cache SII resuelve expediente | `produccion-expediente` | `sii-cache-expediente` |
| `idExpediente > 0` | `produccion-expediente` | `explicit-idExpediente` |

### Errores funcionales sugeridos

| Codigo | Condicion |
|---|---|
| `TIPDOC-CTX-NOT-RESOLVED` | No se pudo resolver tramite ni expediente |
| `TIPDOC-CTX-WORKFLOW-FIELD-NOT-FOUND` | Ruta sin campo `campo_tramite = 1` |
| `TIPDOC-CTX-WORKFLOW-TASK-NOT-FOUND` | No existe fila en `dat_adic_tar{ruta}` |
| `TIPDOC-CTX-WORKFLOW-ROUTE-INVALID` | Nombre de ruta dinamica invalido |
| `TIPDOC-CTX-TRAMITE-NOT-FOUND` | Texto de tramite no cruza con `tipo_doc_entrante` |
| `TIPDOC-CTX-EXTERNAL-EXPEDIENTE-NOT-FOUND` | Radicado externo sin relacion a expediente |

## Rutas esperadas de implementacion

### DTOs

```text
MiApp.DTOs/DTOs/GestorDocumental/TipologiasDocumentales/
```

Actualizar o extender:

```text
SolicitaListaTipologiasDocumentalesRequest
```

### Services

```text
MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/
```

Agregar o extender:

```text
IContextoTipologiaResolverService
ContextoTipologiaResolverService
ContextoTipologiaResuelto
ServiceSolicitaListaTipologiasDocumentales
TipologiasDocumentalesErrorCatalog
TipologiasDocumentalesErrorResponseFactory
```

### Repository

```text
MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/
```

Agregar solo si no existe pieza reusable:

```text
IContextoTipologiaResolverRepository
ContextoTipologiaResolverRepository
```

### API/DI

```text
DocuArchi.Api/Controllers/GestorDocumental/TipologiasDocumentales/
DocuArchi.Api/Infrastructure/DependencyInjection/
```

### Tests

```text
DocuArchiCore/tests/TramiteDiasVencimiento.Tests/
Tools/e2e-agent/test/
Tools/e2e-agent/reports/
```

### Documentacion

```text
Docs/GestorDocumental/TipologiasDocumentales/Core/
Docs/GestorDocumental/AlmacenamientoDocumental/Core/ProviderRadicacion/
```

## Riesgos detectados

| Riesgo | Mitigacion |
|---|---|
| Inyeccion por tabla dinamica `dat_adic_tar{ruta}` | Validar nombre de ruta con regex estricta y/o resolver contra metadata existente |
| Confundir `IdTipoRadicado` con `idTipoTramite` | Documentar y probar que son conceptos distintos |
| Exponer ID legacy de lista de chequeo | Mantener `tipo_doc_series.Id_Tipo_Doc_Series` como ID publico |
| Devolver vacio ante contexto no resuelto | Error funcional con codigo y requestId |
| Duplicar provider RADICACION | Reutilizar o alinear con fuentes ya documentadas en SCRUM-282 |
| Romper compatibilidad SCRUM-303 | Pruebas de regresion con requests actuales |
| E2E falso con mocks | E2E opt-in, login real, API real, datos reales |

## Decision arquitectonica

La implementacion debe incorporar un resolver antes del despacho a repositorio de tipologias. Este resolver no reemplaza el repository de SCRUM-303; lo alimenta con parametros canonicos.

Forma correcta:

```text
Request HTTP
-> Controller
-> ServiceSolicitaListaTipologiasDocumentales
-> ContextoTipologiaResolverService
-> ContextoTipologiaResolverRepository
-> ContextoTipologiaResuelto
-> Repository actual de tipologias
-> AppResponses<List<ResponseDropdownDto>>
```

Forma incorrecta:

```text
Controller
-> if/else con SQL
-> lista de tipologias
```

Forma incorrecta:

```text
Request sin idTipoTramite
-> idTipoTramite = 0
-> lista vacia
```

## Checklist para implementador

- [ ] Leer SCRUM-303 completo antes de tocar codigo.
- [ ] Leer SCRUM-282 provider RADICACION antes de crear repositorios nuevos.
- [ ] Confirmar nombres reales de servicios y repositorios actuales.
- [ ] Implementar resolver reutilizando patrones existentes.
- [ ] Validar estrictamente tabla dinamica.
- [ ] Mantener compatibilidad de contrato.
- [ ] Agregar logs estructurados.
- [ ] Agregar pruebas focales.
- [ ] Agregar E2E real.
- [ ] Actualizar documentacion tecnica de cada archivo tocado.
- [ ] Ejecutar build, tests y E2E.
- [ ] Ejecutar `opsxj prompt-review` sobre el prompt/documentacion del cambio.
