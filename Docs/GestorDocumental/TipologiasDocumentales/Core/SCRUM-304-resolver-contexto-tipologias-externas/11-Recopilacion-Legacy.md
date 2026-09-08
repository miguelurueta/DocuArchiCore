# Recopilacion Legacy

## Hallazgo principal

El problema no esta en la tipologia final sino en la resolucion previa del tramite o expediente. El legado resolvia tramites de workflow y externos consultando fuentes alternas cuando la plantilla de radicacion no tenia el tramite.

## Cadena workflow legacy

```text
idTareaWorkflow + idRutaWorkflow + nombreRutaWorkflow
-> configuracion_listado_ruta.campo_tramite = 1
-> dat_adic_tar{nombreRuta}.{Nombre_Campo}
-> tipo_doc_entrante.id_Tipo_Doc_Entrante
-> ra_dig_tipos_docum_lista_chequeo / tipo_doc_series
```

## Tramite externo legacy

```sql
SELECT id_Tipo_Doc_Entrante
FROM tipo_doc_entrante
WHERE nombre_tramite = @nombreTramite
  AND tipo_tramite = 2
```

## Radicado externo con expediente

```sql
SELECT expediente_archivo_ID_EXPEDIENTE
FROM ra_relacion_radicado_externo_expediente
WHERE RadicadoExterno = @radicadoExterno
```

## Fuentes modernas detectadas

En provider RADICACION existen fuentes reutilizables para:

- `ra_sii_cache_exepediente`
- `ra_relacion_radicado_externo_expediente`
- `ra_rel_copia_wf_produccion`
- `ra_respuesta_radicado`

Estas fuentes ya usan `DapperCrudEngine + QueryOptions` y validaciones de identificador en rutas dinamicas de radicacion. Deben revisarse antes de duplicar consultas.

## Patron workflow moderno

`WorkflowInboxQueryBuilder` contiene politica de validacion para `NombreRuta` y columnas dinamicas de workflow. SCRUM-304 debe reutilizar esa idea o extraer un helper equivalente para `dat_adic_tar{NombreRutaWorkflow}`.
