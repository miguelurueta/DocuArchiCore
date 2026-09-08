# Flujo Oficial

## Secuencia

1. Controller recibe `GET /api/gestor-documental/tipologias-documentales`.
2. Controller valida claim `defaulalias`.
3. Controller obtiene `usuarioid` si existe.
4. Controller envia request, alias, requestId y usuarioId al service.
5. Service normaliza `Contexto`.
6. Service invoca `IContextoTipologiaResolverService`.
7. Resolver decide contexto final.
8. Service despacha al repository de tipologias existente/refactorizado.
9. Service deduplica por `Id`, filtra ids invalidos y ordena por descripcion.
10. Service retorna `AppResponses<List<ResponseDropdownDto>>`.

## Orden de resolucion

### 1. Directo por `IdTipoTramite`

Si `IdTipoTramite > 0`, el resolver conserva el contexto solicitado cuando sea `RADICACION` o `WORKFLOW`.

Fuente: `explicit-idTipoTramite`.

### 2. Workflow dinamico

Si no hay `IdTipoTramite` y llega `IdTareaWf`:

1. Consultar `INICIO_TAREAS_WORKFLOW` por `ID_TAREA`.
2. Obtener `Rutas_Workflow_id_Ruta` como ruta workflow efectiva.
3. Si no existe ruta efectiva, retornar `TIPDOC-WF-ROUTE-NOT-RESOLVED`.
4. Si el request trae `IdRutaWf > 0`, validar que coincida con la ruta efectiva; si no coincide, retornar `TIPDOC-WF-ROUTE-MISMATCH`.
5. Consultar `configuracion_listado_ruta` con la ruta efectiva.
6. Obtener `Nombre_Campo` con `campo_tramite = 1`.
7. Consultar `rutas_workflow` por la ruta efectiva.
8. Obtener `Nombre_Ruta` como `NombreRutaWorkflow`.
9. Validar `NombreRutaWorkflow`.
10. Validar `Nombre_Campo`.
11. Consultar `dat_adic_tar{NombreRutaWorkflow}` por `INICIO_TAREAS_WORKFLOW_ID_TAREA`.
12. Resolver tramite en `tipo_doc_entrante` por descripcion.
13. Si falla, resolver por `nombre_tramite` y `tipo_tramite = 2`.

Fuente: `workflow-dat-adic-tar`.

### 3. Radicado externo

Si no se resolvio tramite y llega `RadicadoExterno`:

1. Consultar `ra_relacion_radicado_externo_expediente`.
2. Si existe expediente, contexto final `PRODUCCION`.

Fuente: `radicado-externo-expediente`.

### 4. SII/cache

Si no se resolvio y llegan `Matricula` y `NombreGabinete`:

1. Consultar `ra_sii_cache_exepediente`.
2. Si existe expediente, contexto final `PRODUCCION`.

Fuente: `sii-cache-expediente`.

### 5. Directo por expediente

Si llega `IdExpediente > 0`, contexto final `PRODUCCION`.

Fuente: `explicit-idExpediente`.

## Falla controlada

Si no se resuelve tramite, expediente, serie ni subserie, retornar `TIPDOC-CTX-NOT-RESOLVED`.
