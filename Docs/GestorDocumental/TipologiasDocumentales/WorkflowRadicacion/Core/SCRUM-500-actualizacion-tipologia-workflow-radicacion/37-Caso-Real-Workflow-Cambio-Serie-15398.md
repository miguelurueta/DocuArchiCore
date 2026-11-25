# E2E real Workflow entre series y subseries — SCRUM-500

**Estado: PASS técnico con verificación independiente.** El usuario pidió continuar después de revisar la operación concreta. Un único PATCH cambió CONTABIL/15398 del radicado 2500466700033 de Informe Del Contratista 200 a Factura 44, con clasificación 49/13/18 → 49/5/9. No se revirtió al terminar. El host temporal está detenido.

Continúa [34 — búsqueda de candidatos](34-Busqueda-Candidatos-E2E-Workflow-Y-Permisos.md) y aplica el [contrato 06](06-Contrato-HTTP.md). La [matriz 14](14-E2E-Real-Supervisado.md) y el [cierre de matriz 38](38-Cobertura-E2E-Real-Acordada.md) distinguen este caso de los demás resultados y sus límites.

## Resultado observado

| Comprobación | Antes | Después |
|---|---|---|
| Tipología | 200 / Informe Del Contratista | 44 / Factura |
| Área / serie / subserie | 49 / 13 / 18 | 49 / 5 / 9 |
| Auditorías de inventario | 0 | 1; nueva 12712 |
| Auditorías de documento | 8 | 9; nueva 57385 |
| Documentos XML | 8 | 8 |
| Otros documentos / inventarios / índices SQL | 7 / 7 / 7 | 7 / 7 / 7, mismos hashes |

HTTP **200 OK**, success=true, CambioAplicado=true, duración **487 ms**. RequestId **0HNQAFRMN8PDG:00000001**. El login productivo real emitió JWT para Gestión 32 / Workflow 63 (Melbaa), con permiso wf.documentos.cambiar-tipologia; aliases DA/WF y destinos de datos comprobados. Tarea **931**, ruta **9**, actividad **92**, propietario directo y de flujo 63; el caso parte de FechaSeleccion=null. No se fabricó un JWT ni se cambiaron perfiles o asignaciones para esta prueba.

Inventario **21182**, expediente **526** abierto/electrónico, índice SQL **3456**, regla **266** del trámite **298**. La selección Factura pertenece a serie 5 / subserie 9, distinta de los IDs anteriores 13/18. La regla tiene UNICO=0. La existencia de otra Factura en el radicado no se trató como una restricción de unicidad inexistente.

## Petición ejecutada

```http
PATCH /api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/15398
Content-Type: application/json
```

```json
{
  "Contexto": "WORKFLOW",
  "NombreGabinete": "CONTABIL",
  "IdTareaWf": 931,
  "IdRutaWf": 9,
  "Radicado": "2500466700033",
  "IdTipologiaDocumental": 44
}
```

## Coherencia y auditoría

La respuesta HTTP expone la identidad, Contexto=WORKFLOW y clasificación persistida. Se compararon los campos de clasificación reales y los restantes campos de gabinete/inventario mediante hashes: **41** campos ajenos del gabinete y **45** del inventario conservados. CONTABIL no contiene NOMBREAREA en el esquema observado; se respeta su ausencia. El nombre de área del inventario y de la respuesta es ADMINISTRACION.

El índice existente 3456 cambia solo su tipología. El XML conserva ocho DocumentoIndizado y un único nodo 21182, que pasa a Factura. La comparación estructural completa excluye únicamente la tipología de ese nodo; sus otros datos y los siete documentos ajenos conservan su digest. No se agregan documentos, inventarios o índices. Además, lecturas independientes conservan íntegros siete registros documentales de los gabinetes CONTABIL/CREDITO, siete inventarios y siete índices ajenos del expediente.

Las auditorías **12712 / 57385** contienen payload idéntico y operación **7b11a8c6-31d3-4598-919c-606b223ab53e**, usuario 32, contexto WORKFLOW, tarea/ruta 931/9, regla 266 y CambiaXml=true. La verificación acredita una fila exacta de cada auditoría para esa operación. Comprueba los ocho valores anteriores reales y los ocho nuevos persistidos de gabinete/inventario, así como el índice anterior y el texto nuevo.

La inconsistencia textual previa queda auditada: el gabinete tenía IDs 13/18 pero textos COMPROBANTES / Comprobantes De Egresos. No se sustituyeron esos valores anteriores por los nombres canónicos de otra clasificación al auditar. El resultado adopta los datos de la regla seleccionada.

RequestId coincide con el log persistence/estado ok del usuario 32 y cambioAplicado=true. La ejecución pasa diez comprobaciones; la verificación independiente contrasta SQL, XML, campos ajenos, cohorte protegida, auditoría exacta y correlación. Contraseña, JWT, cadenas de conexión, contenido XML crudo y rutas físicas no se publican en las evidencias.

## Entorno y límites

API completa en Production, con los seis ensamblados iguales a los del directorio de las pruebas existentes. El host se inició fuera del sandbox por la restricción EventLog ya comprobada en el caso anterior; no se alteró configuración de aplicación o almacenamiento. Las 61 fuentes productivas y 20 de almacenamiento conservan sus hashes. No se repitieron las suites automatizadas ni se ejecutó otro PATCH para verificar o restaurar.

Solo se ejecutó este caso acordado. No se cambiaron 15399 ni la tarea 931 para otra cuenta. Este PASS no es aprobación arquitectónica global, reconstrucción de commits finales, publicación o cierre de Jira.

## Evidencias

[320 — preflight SQL/XML](Evidencias/320-preflight-real-workflow-cruce-15398.json), [321 — host Production](Evidencias/321-host-real-workflow-cruce-arranque.json), [322 — login y preflight real](Evidencias/322-login-real-workflow-cruce-15398.json), [323 — HTTP y antes/después](Evidencias/323-e2e-real-workflow-cruce-15398-resultado.json), [324 — lectura independiente/auditorías](Evidencias/324-e2e-real-workflow-cruce-15398-verificacion.json), [325 — host detenido](Evidencias/325-host-real-workflow-cruce-detenido.json).
