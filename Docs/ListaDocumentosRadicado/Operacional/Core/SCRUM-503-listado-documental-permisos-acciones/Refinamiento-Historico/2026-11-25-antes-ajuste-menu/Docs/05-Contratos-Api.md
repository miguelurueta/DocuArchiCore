# SCRUM-503 — Contrato aditivo candidato

Frontera de esta entrega: actualizar la API de listado existente y sus acciones/capacidades por fila. Los permisos se consumen para esa respuesta. El DELETE documental y su pipeline ya existen y se reutilizan; no se diseña otro esquema de eliminación ni se construyen los módulos futuros completos. Las referencias de otros orígenes amplían el contexto del componente compartido, no crean otra API.

Propuesta concreta basada en el frontend real solicitada por el usuario: [12-Propuesta-Contrato-Listado-Segun-Frontend.md](12-Propuesta-Contrato-Listado-Segun-Frontend.md). Precisa las extensiones de este candidato, negociación opcional de acciones v2, metadata existente de respuesta/configuración, ejemplos JSON y adaptaciones FE necesarias. Sigue siendo una propuesta sin implementar ni aprobar por pruebas runtime.

Por instrucción posterior del usuario se incorpora esa propuesta como base técnica de las especificaciones/tareas, con [aceptación y trazabilidad 13](13-Plan-Tareas-Y-Aceptacion.md) y [traspaso frontend 06](06-Documento-Tecnico-Frontend.md). Esta preparación no cambia el estado de implementación ni ejecuta pruebas reales.

Estado: propuesta revisable, todavía no implementada ni observada por HTTP. Q-01 incluye resolución propia de Producción, DocuArchi y Migración. Q-02 conserva la regla actual RA. Q-03 aprueba firma propia RA/MIG/COR; Q-05 aprueba seis campos de consulta de historial. Esquema aplicado por el usuario y verificado en evidencia 015, con columnas INT NOT NULL DEFAULT 0; lectura/claims/metadata y pruebas pendientes. Los nombres nuevos del contrato/claims siguen sujetos a revisión y pruebas de serialización.

## Fronteras actuales que se conservan

Fuente de permisos vigente por Q-04: perfiles/administración actuales. La normalización documental RBAC se difiere a una segunda versión; no reemplaza las tres columnas de firma aprobadas ni los seis flags de historial aprobados posteriormente por Q-05. Conservar códigos/capacidades separados por módulo y operación.

| Operación | Contrato verificado en código |
|---|---|
| Consulta | `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query`; autenticada, SourceModule CONSULTA, sin mutaciones. |
| Operacional | `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query`; autenticada, resolución WF/RA y contexto revalidado por servidor. |
| Acciones actuales | `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/action`; ver resuelve referencia; no utilizarlo como ejecutor genérico de las nuevas operaciones. |
| Tipología | `PATCH /api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/{idDocumento}`; contrato propio SCRUM-500. |
| Visualización | `POST /api/gestor-documental/documentos/visualizacion/resolve`; conservar autenticación, resolución y token técnico, sin permiso funcional de apertura. |
| Eliminar documento | `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}`; reutilizar pipeline/feature flag vigentes del repo nuevo para WF/RA/DA. Q-02 conserva política RA; pruebas de regresión y coherencia con CanDelete pendientes, sin redefinir WF desde el legado. |

Conservar `AppResponses<object>` y las convenciones actuales: `success/message/data/meta/errors` y propiedades PascalCase de Dynamic UI. `Program.cs` fija PropertyNamingPolicy=null. Ambas fachadas sirven `data` como DynamicUiTableDto cuando IncludeConfig=true y DynamicUiRowsOnlyDto cuando es false; el consumidor también tolera Config histórico, lo que no convierte ese wrapper en el contrato actual.

No homogeneizar las respuestas negativas históricas por conveniencia: CONSULTA usa BadRequest para fallos de su recorrido; operacional cataloga 400/403/404/409/422/500. Antes de cambiar status/message/Code existentes se exigirán pruebas de consumidores y compatibilidad.

## Contexto e identidad

Fuentes de firma aprobadas y columnas verificadas en 015, aún sin integración backend:

| Código candidato | Nueva columna en tabla existente |
|---|---|
| `ra.firma.digital` | `perfilar_usuario_radicador.FIRMA_DIGITAL_DOCUMENTO_RA` |
| `mig.firma.digital` | `remit_dest_interno_perfil_produccion.FIRMA_DIGITAL_DOCUMENTO_MIG` |
| `gcor.firma.digital` | `remit_dest_interno_perfil_produccion.FIRMA_DIGITAL_DOCUMENTO_COR` |

SQL: [agregar columnas](Sql/01-agregar-permisos-firma-mysql51.sql) y [verificar metadatos](Sql/02-verificar-permisos-firma.sql). Tipo `INT NOT NULL DEFAULT 0`; únicamente el valor 1 acreditará concesión. No copiar valores de flags WF/GD ni actualizar usuarios como parte del DDL.

Consulta de historial aprobada por Q-05: seis campos descritos en [09](09-Historial-Versiones-Permisos.md), con scripts [03 DA](Sql/03-agregar-permisos-historial-documental-mysql51.sql) y [04 WF](Sql/04-agregar-permiso-historial-workflow-mysql51.sql). El verificador 02 incluye los nueve campos de firma/historial. Preparar SQL no acredita aplicación, emisión de claims ni autorización de APIs ya implementada.

- Conservar `Values.ID`, `ID_ALMACEN`, `NOMBRE_GABINETE`, `ENLASE`, `SOURCE_MODULE`, `Meta.DocumentId`, `IdAlmacen`, `NombreGabinete`, `SourceModule`, Id/RowId y Values/Cells.
- Propuesta: `Meta.DocumentContext` expone referencias canónicas necesarias por origen: ResolutionSource, SourceModule, NombreGabinete y referencias WF/RA aplicables. Radicado sigue requerido en WF/RA; en orígenes nuevos solo si realmente existe. Referencias propias PR/DA/MIG y discriminante de alcance por documento se cerrarán con la exploración 11. No contiene identidad del propietario, aliases de conexión o concesiones del cliente.
- CONSULTA continúa sin mutaciones aunque su resolver interno sea WF/RA. El alias de entrada PRODUCCION hacia RA no acredita un módulo operacional de Producción independiente.
- SourceModule queda desacoplado de CanDelete. El dominio de permiso de una acción no se obtiene concatenando ese texto: GR resuelve por Workflow pero requiere la política concreta de cada acción.
- Las propiedades de contexto enviadas para preparar/ejecutar son referencias que el servidor vuelve a acreditar, nunca una autorización.

Q-01 incorpora tres nuevos orígenes de resolución dentro de la API compartida. Su contrato de entrada y fuentes de acceso están en caracterización. La compatibilidad del alias PRODUCCION cuando se usa el resolver RADICACION se conserva; no debe confundirse con el nuevo resolver independiente de Producción. Los valores definitivos y campos públicos se fijarán junto con pruebas de contrato. CONSULTA conserva lectura sin mutaciones también cuando se amplíen los orígenes admitidos.

La [exploración 11](11-Exploracion-Resolutores-Produccion-DocuArchi-Migracion.md) acredita fuentes PR/DA/MIG en legado/esquema, sin asumir módulos nuevos implementados. PR puede carecer de radicado y MIG no lo almacena; no forzarlos al predicado ENLASE actual. Se propone contexto por documento acreditado para los nuevos orígenes, manteniendo WF/RA. Referencias/alcance, acceso PR compartido/sin expediente, política DA y ACL MIG deben cerrarse antes de fijar DTOs. Identificar un registro no concede acceso ni autoriza otro módulo.

## Descriptores y estado por acción

Reutilizar UiActionDto: ActionId, Label, Icon, Placement, Presentation, Behavior, BehaviorConfig, Request, Children y confirmación. No introducir menús paralelos a MenuActions/RowActions/CellActions.

Propuesta localizada: `Meta.DocumentActions`, diccionario por ActionId con estado tipado en DTOs del componente. Campos candidatos:

| Campo | Semántica candidata |
|---|---|
| Authorized: bool? | Concesión acreditada; null expresa evaluación técnica no resuelta, no una denegación conocida. |
| Eligibility | `eligible`, `blocked`, `selection_required` o `unavailable`; restricciones de documento/versión, separadas de permiso. |
| IntegrationStatus | `connected`, `pending` o `not_applicable`; no determina por sí solo la existencia de un descriptor autorizado. |
| CanPrepare | Puede abrir/preparar el flujo con los datos actuales. No significa que ya se ejecutó una mutación. |
| CanExecute | Solo true con autorización, elegibilidad concreta e integración verificada. No es un token de autoridad para el ejecutor. |
| ReasonCode | Código controlado, sin propietario, SQL, rutas o detalles de conexión. |

Conservar CanDelete con su semántica anterior. No agregar CanView como requisito de apertura. No certificar restaurar/eliminar para una versión que todavía no se seleccionó: `selection_required` distingue esa situación. Un fallo técnico conserva un estado explícito y diagnóstico seguro; no se representa como permiso concedido o rechazo funcional acreditado.

Los descriptores se devuelven para acciones autorizadas, incluso bloqueadas por estado o pendientes de API. Cada fila aporta su decisión. No añadir opciones nuevas operables sin autorización; conservar representaciones históricas compatibles donde corresponda.

## Catálogo candidato y puertos

| ActionId | Flujo | Transporte / límite |
|---|---|---|
| `ver_documento` existente | Resolver y abrir | Integración existente; no depende de CanDelete ni permisos de mutación. |
| `cambiar_tipologia` propuesto | Catálogo, selección/retirada explícita, PATCH y refresco | SCRUM-500 real en los contextos admitidos; no reenviar el body genérico de /action. |
| `firmar_documento` propuesto | Confirmación y preparación | Puerto de firma con certificado; el endpoint de estado o la anotación del visor no lo sustituyen. RA/MIG/COR tendrán permisos propios aprobados en Q-03, denegados por defecto y sin herencia automática WF/GD; fuentes físicas e integración pendientes. |
| `ver_versiones` propuesto | Carga/vacío/error y selección | Puerto de historial sobre `ra_ver_version_documento`; identidad/propiedad caracterizadas en documento 09. Seis campos aprobados por Q-05 y verificados en 015, pendientes de integración; contrato serializado/proveedor por implementar. |
| `reemplazar_documento` propuesto | Archivo, validación de entrada, confirmación | Puerto de reemplazo normal/maestro. Los endpoints PDF existentes no se conectan como ejecutables hasta resolver H03 en su alcance propio. |
| `restaurar_version` propuesto | Referencia canónica de versión y confirmación | Puerto independiente con su propio permiso/propietario/restricciones. No deriva autoridad desde reemplazo o lectura. |
| `eliminar_version` propuesto | Referencia canónica de versión y confirmación | Puerto independiente de eliminar documento y de restaurar. |
| `eliminar_item` existente | Confirmación y DELETE | Revalidación mediante el ejecutor/pipeline moderno ya existente; conservar RA por Q-02 y verificar coherencia de listado/DELETE en WF/DA. No diseñar otra política desde el legado. |

Retirar la exposición de `agregar_item` sin reemplazarla por otra simulación de alta. El comportamiento de llamada directa se caracterizará y documentará de forma compatible; no se construye una API de carga.

Para los puertos no conectados no publicar URL/verbos inventados. Definir OperationKey lógico, entrada canónica, cancelación, error y resultado/refresco; los contratos de versión/archivo/certificado se cerrarán con el proveedor correspondiente antes de afirmar que solo falta transporte.

Historial y versiones: [09-Historial-Versiones-Permisos.md](09-Historial-Versiones-Permisos.md) fija las fuentes verificadas, pertenencia gabinete/documento, dueño de versión distinto del archivo actual y maestros separados. `IdRegistroVersion` candidato usa cadena decimal para conservar BIGINT UNSIGNED; `NumeroVersion` no es la identidad. Filtrar eliminadas, definir orden estable y no fabricar versiones. Los campos de lectura están aprobados por Q-05; su integración y el formato definitivo de fecha siguen pendientes. Las capacidades no conceden ejecutar restauración/eliminación ni sustituyen validación vigente.

## Fragmento ficticio para revisar la separación de estados

No es una respuesta capturada ni certifica una integración. Omite columnas y otras acciones por brevedad:

```json
{
  "data": {
    "Rows": [{
      "Id": "doc-100",
      "Values": {"ID": 100, "ID_ALMACEN": 100, "NOMBRE_GABINETE": "gabinete_ejemplo", "SOURCE_MODULE": "WORKFLOW"},
      "Meta": {
        "DocumentId": 100, "IdAlmacen": 100, "NombreGabinete": "gabinete_ejemplo", "SourceModule": "WORKFLOW", "CanDelete": false,
        "DocumentActions": {
          "cambiar_tipologia": {"Authorized": true, "Eligibility": "eligible", "IntegrationStatus": "connected", "CanPrepare": true, "CanExecute": true, "ReasonCode": null},
          "reemplazar_documento": {"Authorized": true, "Eligibility": "eligible", "IntegrationStatus": "pending", "CanPrepare": true, "CanExecute": false, "ReasonCode": "INTEGRATION_PENDING"}
        }
      }
    }],
    "MenuActions": [{"ActionId": "reemplazar_documento", "Label": "Reemplazar documento", "Placement": "row", "Presentation": "menu_item", "Behavior": "client_event", "BehaviorConfig": {"eventName": "gestor_documental.reemplazar_documento", "operationKey": "documentos.reemplazo"}, "Request": {"RowIdField": "ID", "PayloadFields": {"IdDocumento": "ID", "NombreGabinete": "NOMBRE_GABINETE"}}}]
  }
}
```

El maestro general puede producir el descriptor de reemplazo con normal=0. La preparación con API pendiente conserva la fila y no devuelve un éxito de mutación. Los callbacks siempre contrastan el contexto/tarea que originó la acción antes de refrescar la pantalla.

## IncludeConfig y adaptación frontend

Con true se devuelve configuración completa autorizada; con false se conservan decisiones/contexto por fila sin cambiar el shape de solo filas. Propuesta por contrastar: una versión opaca de contexto/configuración en ambos modos para solicitar configuración al cambiar permisos/contexto, compatible y ausente por defecto en otras tablas. No es prueba de autorización ni contiene datos privados. Su ubicación definitiva se cerrará al revisar todos los consumidores del DTO compartido; no se declara ya añadida.

El React actual ya transforma Dynamic UI y fuerza client_event; su tipo de Meta solo declara la capacidad CanDelete. El prompt frontend debe extender tipos y handlers desde este contrato, no recrear permisos ni comparar propietarios. SCRUM-503 entrega el paquete backend; no modifica ese repo.

## Puente exacto con SCRUM-500

Id/RowId `doc-100` es presentación; ID/IdAlmacen 100 alimenta `{idDocumento}`. IdTareaWorkflow/IdRutaWorkflow del contexto canónico alimentan IdTareaWf/IdRutaWf del PATCH. El listado actual usa int32 para esas referencias; la tarea PATCH admite entero positivo int64: no ampliar silenciosamente todos los resolutores ni perder precisión en el consumidor.

Enviar únicamente Contexto, NombreGabinete, IdTipologiaDocumental presente y las referencias permitidas por WF/RA. Null significa retirada, no sondeo de permiso. Omitir SourceModule, ResolutionSource, WorkflowAccessMode, VersionContrato, claims y propietario. Distinguir ID de catálogo canónico de ID de regla.

Respetar CambioAplicado=false, clasificación persistida y nulls de retirada; conservar tarea/filtros/orden/página cuando corresponda. GR sigue sin ampliación contractual del PATCH. Ningún GET/listado ejecuta preparadores transaccionales ni recuperación SQL/XML para decidir visibilidad.

## Errores y aceptación requerida

Aplican ERR-01..08: conservar message/códigos/HTTP existentes; propagar causa conocida o desconocida y fallos sin excepción; añadir diagnóstico seguro disponible en Production, sanitizar antes de truncar y correlacionar por RequestId. Reutilizar catálogo/factory operacional e infraestructura existente. Probar la respuesta HTTP serializada, no solo objetos construidos.

Este borrador no cierra las fuentes/contratos pendientes de historial, versión, maestros o firma, ni equivale al paquete frontend final. Los ejemplos de aceptación deben sustituirse/complementarse con JSON observado y evidencia por requisito durante implementación.
