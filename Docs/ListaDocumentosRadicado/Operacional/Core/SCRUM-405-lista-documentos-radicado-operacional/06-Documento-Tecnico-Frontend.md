# Guía técnica de integración frontend — estado vigente

## Actualización de integración: SCRUM-503 — 2026-11-26

Esta guía reconcilia SCRUM-405 con la ampliación SCRUM-503; conserva rutas y compatibilidad del consumidor anterior. El diseño, cambios y evidencias de la ampliación permanecen en [su guía propia](../SCRUM-503-listado-documental-permisos-acciones/06-Documento-Tecnico-Frontend.md) y [traspaso React](../SCRUM-503-listado-documental-permisos-acciones/22-Prompt-Integracion-Frontend.md). La [versión anterior íntegra](../SCRUM-503-listado-documental-permisos-acciones/Refinamiento-Historico/2026-11-26-antes-actualizar-documentacion-405/manifest.json) conserva los ejemplos/resultados históricos.

## 1. Elegir fachada y origen

| Fachada | Ruta POST | Uso |
|---|---|---|
| Operacional | `/api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query` | Datos, contexto y menú operacional. |
| Consulta | `/api/GestorDocumental/Documentos/ListaDocumentosRadicados/query` | Lectura, `CanDelete=false`; menú v2 solo versiones. |

Utilizar JWT existente. Actor, login y aliases se resuelven en servidor; no enviar usuario, propietario o permisos como prueba de autoridad. `ResolutionSource` selecciona el resolutor, `SourceModule` identifica el origen público.

| Pantalla/origen | `ResolutionSource` / `SourceModule` operacional | Referencias |
|---|---|---|
| Radicación | RADICACION / RADICACION | `Radicado`, `Tipo` opcional. |
| Gestión de Respuesta Workflow | WORKFLOW / WORKFLOW | Radicado, ruta, tarea, `WorkflowAccessMode=GESTION_RESPUESTA`. |
| Bandeja Workflow | WORKFLOW / WORKFLOW | Radicado, ruta, tarea, `WorkflowAccessMode=WORKFLOW_INBOX`. |
| Producción | PRODUCCION / PRODUCCION | `IdRegistroProduccionDocumental` string; redundancias permitidas en contrato 18. |
| DocuArchi | DOCUARCHI / DOCUARCHI | `NombreGabinete`, `IdDocumento`. |
| Migración | MIGRACION / MIGRACION | `IdRegistroMigracion` string; redundancias permitidas en contrato 18. |

Consulta normaliza el origen público a CONSULTA y conserva la resolución Workflow anterior de bandeja. No asumir que reenviar `GESTION_RESPUESTA` hace equivalentes las dos fachadas.

Los IDs de registro PR/MIG son cadenas decimales unsigned: no convertirlos a Number. Producción parte de su contexto con expediente, validado por su módulo; el listado no duplica esa regla. Los orígenes nuevos no envían radicado ficticio, tipo o campos Workflow. [Combinaciones exactas](../SCRUM-503-listado-documental-permisos-acciones/18-Contrato-Referencias-Y-Traspaso-Resolutores.md).

El alias histórico `SourceModule=PRODUCCION` con `ResolutionSource=RADICACION` sigue siendo Radicación; código RA nuevo usa RADICACION. `GESTION_RESPUESTA` no equivale a un origen independiente `GESTION_CORRESPONDENCIA`; no se acreditó una E2E específica de ese módulo.

## 2. Entrada y negociación

Se conserva el DTO existente. [Contrato HTTP](05-Contratos-Api.md) y [referencias completas](../SCRUM-503-listado-documental-permisos-acciones/18-Contrato-Referencias-Y-Traspaso-Resolutores.md):

| Campo | Consumo |
|---|---|
| `DocumentActionsVersion` | Ausente/1: menú anterior. 2: ampliado; solicitarlo cuando los handlers estén preparados. Versión no soportada produce validación. |
| `DocumentRelationScope` | `documentsOnly`; no pedir scopes no implementados. |
| `IncludeConfig` | True: tabla directamente en `data`. False: filas/paginación; reutilizar configuración solo del mismo contexto. |
| `ViewMode` | `flatDocuments` o `hierarchical`; conservar navegación/contexto. |
| `Page`, `PageSize` | Defaults 1/25; tamaño efectivo máximo 5000. |
| `EnablePagination` | Ausente/null equivale a true; false produce `Pagination=null`. |
| `StructuredFilters` | Arreglo de filtros permitidos de presentación; no sustituye ENLASE/ID canónico. |
| `SortField`, `SortDir`, `TableId` | Orden e identidad visual; no conceden acceso. |

No enviar `IdDocumentoResuelto` ni `CamposGabineteResueltos`: son internos/JsonIgnore. No mezclar referencias de otros orígenes con WF/RA.

Request RA usado en la corrida real; sus datos son mutables y requieren acceso de la identidad autenticada:

```json
{
  "ResolutionSource": "RADICACION",
  "SourceModule": "RADICACION",
  "Radicado": "2600576700127",
  "Tipo": "entrante",
  "DocumentActionsVersion": 2,
  "IncludeConfig": true,
  "ViewMode": "flatDocuments",
  "Page": 1,
  "PageSize": 25,
  "StructuredFilters": []
}
```

## 3. Salida y contexto de fila

Conservar `success/message/data/meta/errors`, con PascalCase dentro de Dynamic UI. Configuración: `data.Columns/Rows/MenuActions/CellActions/Pagination`; no existe `data.Config`. Con `IncludeConfig=false`, no esperar configuración/menú nuevos.

| Dato | Tratamiento |
|---|---|
| `Id/RowId` | Aliases de clave visual; no usar `doc-{ID}` como ID persistido. |
| `Values/Cells` | Aliases del contenido; elegir uno sin fusionarlos. |
| `ID`, `ID_ALMACEN` | Documento y referencia histórica de eliminación. |
| `NOMBRE_GABINETE`, `SOURCE_MODULE` | Referencias canónicas, conservadas aunque `CanDelete=false`. |
| `Meta.DocumentContext` | Contexto v2 recibido del backend; conservar con la selección originadora. |
| `Meta.CanDelete` | Semántica existente de eliminación; no deriva autoridad de otras opciones. |
| `meta.ResponseVersion` | `2.0` para v2, con `meta.Metadata.DocumentActionsVersion=2`; sin significado de permisos. |
| `UserClaims` | Colección existente; no se amplía para reconstruir capacidades. |

Fragmento de contexto verificado en los documentos RA 16217/16218, gabinete CONTABIL, total 2:

```json
{
  "ResolutionSource": "RADICACION",
  "SourceModule": "RADICACION",
  "NombreGabinete": "CONTABIL",
  "Radicado": "2600576700127",
  "Tipo": "entrante"
}
```

[Descriptores/contextos reales](../SCRUM-503-listado-documental-permisos-acciones/Evidencias/029-descriptores-reales-pass.json). La [proyección HTTP de Producción](../SCRUM-503-listado-documental-permisos-acciones/Contratos/HTTP-Observado/029-operacional-produccion-real-proyeccion.json) muestra menú/envoltorio observados, con contenido documental y UserClaims omitidos; no es el cuerpo literal de Radicación.

## 4. Menú v2 y despacho

`MenuActions` y `documento_menu.BehaviorConfig.menuItems` usan este orden directo. La apertura permanece fuera del menú; restaurar/eliminar versiones pertenece al módulo de versiones.

| `ActionId` | Texto | Referencias y destino |
|---|---|---|
| `eliminar_item` | Eliminar documento | `IdAlmacen` desde `ID_ALMACEN`, gabinete y `SourceModule`; conservar confirmación/guard existentes. |
| `cambiar_tipologia` | Cambiar tipología | `IdDocumento` desde `ID`, gabinete y contexto; abrir módulo de tipología. |
| `firmar_documento` | Firma digital | Documento/gabinete/contexto al módulo de firma. |
| `ver_versiones` | Versiones del documento | Documento/gabinete/contexto al módulo de versiones. |
| `reemplazar_documento` | Reemplazar documento | Documento/gabinete/contexto al módulo de reemplazo. |

Consulta v2 ofrece solo `ver_versiones`. Cada módulo revalida autorización/contexto/restricciones. No crear `DocumentActions`, propietarios, maestros o permisos inferidos. `CanDelete=false` no oculta las otras cuatro opciones.

`Request.PayloadFields` mapea nombres planos a campos de Values/Cells. Eliminar conserva `RowIdField=ID_ALMACEN`; otras entradas usan `RowIdField=ID`. No usar rutas anidadas como campos planos; conservar `DocumentContext` por separado para adaptar el contrato del ejecutor.

Los handlers interceptan explícitamente cada entrada. Una integración ausente no llama al `/action` genérico ni simula éxito. Destinos comprobados y pendientes: [traspaso React](../SCRUM-503-listado-documental-permisos-acciones/22-Prompt-Integracion-Frontend.md).

## 5. Ejecutores y tipología

WF/RA conservan el PATCH estricto SCRUM-500: `Contexto`, `NombreGabinete`, `IdTipologiaDocumental` presente con valor positivo o null explícito; WF adapta `IdRutaWorkflow/IdTareaWorkflow` a `IdRutaWf/IdTareaWf`; RA utiliza Radicado/Tipo cuando corresponde. No reenviar todo `DocumentContext`, versión del menú, origen del listado, modo Workflow, usuario o claims.

Respetar `CambioAplicado=false`, null intencional y campos ausentes; confirmar después de seleccionar. Los resolutores PR/DA/MIG no amplían el escritor WF/RA ni habilitan escritura GR por inferencia. No modificar almacenamiento para conectar el menú.

Firma/versiones/reemplazo conservan contrato y validación propios. El GET de estado de firma no ejecuta firma y los endpoints PDF no equivalen a reemplazo genérico. La dependencia H03 del ejecutor de reemplazo permanece antes de conectar esa ejecución.

## 6. Errores y reconciliación

Conservar el catálogo HTTP operacional de [05](05-Contratos-Api.md); Consulta mantiene el suyo. Mostrar `errors[].UserMessage` o mensaje funcional seguro; conservar `errors[].Code` y `meta.RequestId`. Consumir `meta.Metadata.Stage/Operation/TechnicalCode/TechnicalDetail` cuando estén disponibles; pueden ser null. No perder causa segura disponible ni exponer SQL, tokens, rutas o trazas.

Su presencia en Network no implementa automáticamente presentación en pantalla o console. Aplicar [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md). HTTP 401 activa autenticación; 400/422 corrigen solicitud; 403 no se eleva por tener menú; 404/409 invalidan selección/contexto según el caso; errores inesperados conservan correlación. HTTP 200 con Rows vacío es éxito vacío.

Al cambiar gabinete, origen, radicado, tarea o modo, cancelar solicitudes anteriores o descartar respuestas obsoletas. Invalidar configuración de otro contexto. Después de ejecutar una opción, refrescar solo su contexto originador; no aplicar respuestas tardías a otra fila ni repetir escrituras inciertas.

## 7. Verificación y tareas del consumidor

[Resultados reales SCRUM-503](../SCRUM-503-listado-documental-permisos-acciones/24-Resultados-E2E-Reales.md): 43 comprobaciones del listado y 12 de descriptores PASS, con API Kestrel y bases existentes. Se verificaron cinco orígenes, ambas fachadas, configuración/solo filas, filtros manipulados, IDs/total por SELECT independiente, menú/payloads/alias histórico y HTTP 400/401. Producción utilizó expediente 575. Las 158 pruebas aisladas incluyen HTTP Production y MySQL desechable para errores/sanitización.

No atribuir estos PASS a navegador, ejecución de opciones o GESTION_CORRESPONDENCIA independiente. Resultados originales SCRUM-405/SCRUM-407: [07-Pruebas.md](07-Pruebas.md) y copia histórica; el caso omitido de historial Workflow no se transforma en PASS.

Implementar FE-01..FE-07 de [SCRUM-503](../SCRUM-503-listado-documental-permisos-acciones/06-Documento-Tecnico-Frontend.md): tipado/negociación, menú, handlers, PATCH estricto, contexto originador, pruebas del consumidor y E2E reales de navegador supervisadas. Esta actualización documental no implementa React ni declara publicación/merge.
