# P-FE — Integrar listado documental, tipología y menú de cinco opciones

Actualizado el 2026-11-26 según la implementación backend SCRUM-503 y el contrato de tipología SCRUM-500. Este es el único prompt frontend de la entrega; sus apartados son tareas internas. Ejecutarlo en el repositorio React con sus instrucciones locales. Esta revisión sustituye la propuesta anterior de matrices de capacidades, grupos avanzados y preparación completa de ejecutores dentro del listado.

## ROL ESPERADO

Actúa como arquitecto e implementador senior React/TypeScript del workbench documental. Inspecciona componentes, contratos y pruebas antes de editar. Integra la respuesta Dynamic UI real y el menú exacto: Eliminar documento, Cambiar tipología, Firma digital, Versiones del documento y Reemplazar documento, en ese orden.

## OBJETIVO

Tipo: frontend. Consumir desde React los contratos existentes del servidor, sin modificar funciones o métodos C# productivos.

El listado entrega datos, referencias y descriptores. Cada módulo valida su contexto, permisos, restricciones y ejecución. No reconstruir autorización en React ni exigir una matriz nueva al backend. Preservar la integración DELETE y apertura existentes; integrar el cambio de tipología WF/RA mediante el GET/PATCH vigente y despachar las demás opciones hacia sus módulos verificados.

No modificar backend, almacenamiento o escritores SQL/XML. No construir firma, historial/restauración/eliminación de versiones o reemplazo como efecto lateral de conectar el menú. Un módulo sin ejecutor verificado permanece como integración pendiente explícita, sin llamada inventada, handler vacío o éxito simulado. No declarar completada una operación por mostrar su entrada.

## CONTEXTO OBLIGATORIO Y PRECEDENCIA

Raíz React observada: `D:/imagenesda/React/DocuArchiCore.react`. Confirmar raíz, rama/worktree, HEAD e instrucciones propias antes de editar. Conservar cambios ajenos. Identificar el SCRUM frontend real y su carpeta de documentación; no crear identificadores ficticios ni adoptar SCRUM-503 como dueño automático de React.

Las referencias siguientes son relativas al coordinador, `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore`. Si la sesión frontend no comparte estos archivos, recibir un paquete equivalente antes de implementar lo que depende de ellos, sin credenciales/tokens. No basarse solo en memoria de la conversación.

Fuentes vigentes, con prioridad sobre la exploración inicial o el P-BE anterior:

1. [Contrato HTTP SCRUM-503](../../../ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones/05-Contratos-Api.md), [referencias por origen](../../../ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones/18-Contrato-Referencias-Y-Traspaso-Resolutores.md) y [ajuste del menú](../../../ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones/14-Ajuste-Menu-Cinco-Opciones.md).
2. [Guía frontend SCRUM-503](../../../ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones/06-Documento-Tecnico-Frontend.md) y [traspaso de handlers](../../../ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones/22-Prompt-Integracion-Frontend.md).
3. [Guía del componente SCRUM-405 actualizada](../../../ListaDocumentosRadicado/Operacional/Core/SCRUM-405-lista-documentos-radicado-operacional/06-Documento-Tecnico-Frontend.md) y [contrato actualizado](../../../ListaDocumentosRadicado/Operacional/Core/SCRUM-405-lista-documentos-radicado-operacional/05-Contratos-Api.md).
4. [Resultados reales SCRUM-503](../../../ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones/24-Resultados-E2E-Reales.md), [commits/entorno y hashes](../../../ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones/Evidencias/029-e2e-real-consolidada.json), [descriptores/contextos reales](../../../ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones/Evidencias/029-descriptores-reales-pass.json) y [proyección HTTP de Producción](../../../ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones/Contratos/HTTP-Observado/029-operacional-produccion-real-proyeccion.json). La proyección omite contenido/UserClaims y no es una respuesta literal de Radicación.
5. [PATCH estricto SCRUM-500](../../../GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/06-Contrato-HTTP.md), [integración](../../../GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/13-Integracion-HTTP-Y-E2E.md) y [exploración de Gestión de Respuesta](../../../GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/26-Refinamiento-Propuesto-Gestion-Respuesta-Workflow.md). Esta última es propuesta, no ampliación implementada del escritor.

La exploración original y [P-BE](PROMPT-BE-ACTUALIZAR-LISTADO-DOCUMENTAL-PERMISOS-Y-ACCIONES.md) conservan antecedentes; sus apartados incompatibles no reabren las decisiones confirmadas. No solicitar otra vez matrices, maestros o políticas retiradas del listado. Si el entorno desplegado difiere del contrato probado, informar la diferencia concreta y avanzar con trabajo independiente sin cambiar la política desde React.

## ESTADO BACKEND QUE SE DEBE RESPETAR

SCRUM-503 acreditó 158 pruebas aisladas correctas y 55 comprobaciones reales backend: 43 del listado/OpenAPI/negativos y 12 de descriptores. Las reales usaron Program de API sobre Kestrel, JWT y bases existentes, con cuatro trabajos automáticos retirados del host temporal y sin dobles de los servicios. No ejecutaron opciones del menú, navegador o una E2E específica de GESTION_CORRESPONDENCIA. Los errores Production/proveedor se probaron aparte con TestServer y MySQL desechable.

Los commits y hashes están en 029; no confundir revisión local con publicación, merge o despliegue. Confirmar URL, versión real y disponibilidad al integrar. Los datos de esas E2E son mutables y no autorizan nuevas escrituras por reutilizarlos.

## INSPECCIÓN Y REUTILIZACIÓN DEL CONSUMIDOR

Inspeccionar las fuentes vigentes de `src/modules/documentalWorkbench/` y sus pruebas:

- `types/listaDocumentos.types.ts`, `types/documentalWorkbench.types.ts` y `ports/documentalDataSource.port.ts`.
- `services/listaDocumentosRadicados.service.ts` y cliente de eliminación existente.
- `adapters/listaDocumentosQueryPlan.mapper.ts`, `listaDocumentosTable.mapper.ts`, `documentosAction.mapper.ts`.
- `dataSources/listaDocumentosRadicados.dataSource.ts` y `hooks/useDocumentalTableController.ts`.
- Workbench, visor, guards de cambios pendientes y clientes de tipología existentes en `src/modules/almacenamientoDocumental/services/`.

En la inspección actual, el queryPlan exige radicado antes de discriminar el origen y el datasource conserva fallback genérico para acciones distintas de eliminar. Corregir solo lo necesario: PR/DA/MIG no requieren radicado ficticio; los cuatro handlers nuevos no deben caer indiscriminadamente en `/action`. Conservar el puerto, cliente HTTP, UI y recorrido existentes; no crear otro workbench o sistema de permisos.

### Contexto del backend consumido, solo lectura

Estas referencias describen código existente y no son tareas para crear o modificar backend. Los controllers del listado están en `DocuArchi.Api/Controllers/GestorDocumental/Documentos/`, dentro de la convención `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`. Conservan `[ApiController]`, `[Authorize]` y `AppResponses<T>`. Su responsabilidad es delegar a service/use case: no SQL y no acceso directo a repositorios desde la frontera HTTP. El acceso de datos existente utiliza `DapperCrudEngine` y `QueryOptions`.

La fachada operacional conserva `OperationalDocumentListErrorCatalog`, `OperationalDocumentListErrorDescriptor` y `OperationalDocumentListErrorResponseFactory`; corresponden al patrón ErrorCatalog/ErrorDescriptor/ErrorResponseFactory y Sanitizacion de diagnóstico con descripciones controladas. Consulta conserva sus errores propios. No implementar esas piezas en React ni cambiar su contrato para facilitar el mapeo.

La observabilidad backend ya revisada correlaciona `requestId`, `usuarioId` resuelto, `durationMs`, `errorCode`, `metaStatus`, etapa/operación y código técnico. Esos campos de log no se convierten en datos obligatorios de UI ni autoridad del cliente. No registrar tokens, passwords, connection strings, contenido documental o SQL sensible. No mostrar ex.Message crudo. Confirmar la versión real y OpenAPI antes de atribuir a un entorno la implementación local probada.

## RESTRICCIONES CRÍTICAS

Conservar el contrato de cinco entradas, la separación de módulos y el PATCH estricto descritos en este prompt. No inventar capacidades, rutas o respuestas. No modificar backend, datos, almacenamiento o código ajeno. Cada ejecutor acredita su autorización; el frontend conserva contexto, presentación y errores sin sustituir esa decisión. Las referencias de solo lectura anteriores no amplían este alcance frontend.

## 1. ENTRADA DEL LISTADO Y CONTEXTO POR ORIGEN

Conservar las dos rutas POST y sus contratos/catálogos propios:

| Fachada | Ruta |
|---|---|
| Operacional | `/api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query` |
| Consulta | `/api/GestorDocumental/Documentos/ListaDocumentosRadicados/query` |

`ResolutionSource` elige el resolutor. En operacional, `SourceModule` corresponde al origen; Consulta conserva su normalización pública a CONSULTA y lectura. `GESTION_RESPUESTA` es modo de Workflow, no un resolutor independiente GESTION_CORRESPONDENCIA.

| Origen | Referencias públicas |
|---|---|
| RADICACION | `Radicado`, `Tipo` opcional entrante/saliente. |
| WORKFLOW | `Radicado`, `IdRutaWorkflow`, `IdTareaWorkflow`; modo operacional `GESTION_RESPUESTA` o `WORKFLOW_INBOX`. |
| PRODUCCION | `IdRegistroProduccionDocumental` string decimal unsigned; `NombreGabinete`, `IdDocumento`, `IdExpediente` redundantes opcionales según contrato 18. |
| DOCUARCHI | `NombreGabinete`, `IdDocumento` positivo. |
| MIGRACION | `IdRegistroMigracion` string decimal unsigned; gabinete/documento redundantes opcionales según contrato 18. |

No convertir IDs de registro PR/MIG a Number ni confundirlos con el documento almacenado. PR parte del contexto con expediente de su módulo; no incorporar validadores locales de expediente/niveles/permisos para pedir el listado. Los nuevos orígenes omiten radicado, tipo y campos Workflow. No enviar `IdDocumentoResuelto` ni `CamposGabineteResueltos`, que son internos/JsonIgnore.

WF/RA conservan su contrato. El alias histórico `SourceModule=PRODUCCION` con `ResolutionSource=RADICACION` sigue siendo RA; no invoca Producción independiente. Consulta conserva su resolución Workflow anterior de bandeja y no adopta automáticamente el modo operacional del body. No cambiar de fachada, identidad u origen para superar una denegación.

Actor, aliases y permisos proceden del servidor/JWT. No añadir `usuario`, propietario, maestro o capacidades al request como prueba de autoridad. Mantener `StructuredFilters` como filtros de presentación, sin utilizar ID/ENLASE para sustituir el ámbito canónico.

## 2. NEGOCIACIÓN Y CONTRATO DE SALIDA

`DocumentActionsVersion` ausente/1 mantiene el menú anterior. Solicitar 2 cuando estén preparados los handlers/adaptadores de la integración; el backend devuelve `meta.ResponseVersion="2.0"` y `meta.Metadata.DocumentActionsVersion=2`. No añadir `ActionsConfigKey` o interpretar esos campos como permisos. Versión no soportada produce validación; operacional conserva HTTP 400 con `GD_OPERATIONAL_DOCUMENT_LIST_INVALID_REQUEST`.

Se conserva el envoltorio `success/message/data/meta/errors`, PascalCase de Dynamic UI y aliases `Id/RowId`, `Values/Cells`. `IncludeConfig=true` entrega tabla directamente en `data`, con `Columns/Rows/MenuActions/CellActions/Pagination`; no existe `data.Config`. False entrega filas/paginación y exige reutilizar configuración solo del mismo contexto. Invalidarla al cambiar origen, gabinete, documento, radicado, tarea, modo o versión de presentación aplicable.

Conservar `ID`, `ID_ALMACEN`, `NOMBRE_GABINETE`, `SOURCE_MODULE`, `Meta.CanDelete` y, en v2, `Meta.DocumentContext`. El origen/contexto permanece aunque CanDelete=false. Guardar el contexto recibido junto a la fila y selección originadora; no reconstruirlo desde etiquetas o RowId visual `doc-...`. La colección UserClaims existente no se amplía para esta entrega.

No incorporar `Meta.DocumentActions`, Authorized, Eligibility, IntegrationStatus, CanPrepare, CanExecute, ReasonCode, propietarios o maestros como contrato supuesto del listado. El menú no concede autoridad para ejecutar.

## 3. CINCO ENTRADAS DIRECTAS Y HANDLERS

Consumir `MenuActions` y `documento_menu.BehaviorConfig.menuItems` en este orden, con estos textos exactos:

| ActionId | Label | Payload plano del descriptor |
|---|---|---|
| `eliminar_item` | Eliminar documento | RowIdField `ID_ALMACEN`; `IdAlmacen=ID_ALMACEN`, `NombreGabinete=NOMBRE_GABINETE`, `SourceModule=SOURCE_MODULE`. |
| `cambiar_tipologia` | Cambiar tipología | RowIdField `ID`; `IdDocumento=ID`, `NombreGabinete=NOMBRE_GABINETE`. |
| `firmar_documento` | Firma digital | Mismo mapeo plano de documento/gabinete. |
| `ver_versiones` | Versiones del documento | Mismo mapeo plano de documento/gabinete. |
| `reemplazar_documento` | Reemplazar documento | Mismo mapeo plano de documento/gabinete. |

Consulta v2 ofrece únicamente `ver_versiones`. No grupo avanzado, apertura ni restaurar/eliminar versión en el menú raíz. La apertura conserva su interacción/guard/autenticación/resolución técnica existentes, sin nueva comparación de propietario o permiso funcional.

`Request.PayloadFields` referencia campos planos de Values/Cells. El handler conserva aparte `Meta.DocumentContext` para adaptar el contrato de su módulo; no introducir rutas anidadas como si fueran campos planos. CanDelete conserva el guard/confirmación existentes de eliminación y no oculta las otras cuatro entradas.

Usar handlers explícitos por ActionId; mantener el mismo recorrido componente → datasource/puerto → adaptador existente. No llamar `/action` para entradas nuevas sin contrato. No inventar rutas HTTP ni responder éxito desde un doble en producción. Si falta el ejecutor de un módulo, registrar su integración pendiente y manejarla explícitamente con la UI existente; no declararla ejecutada o terminada ni diseñar sus permisos desde este prompt.

## 4. CAMBIO DE TIPOLOGÍA WF/RA CON GET/PATCH REALES

Reutilizar el cliente/variante GET realmente usado por el módulo y confirmar sus parámetros. GET V2 presenta `tipologias[].id` del catálogo; no enviar ID de regla histórica. Sus indicadores de selección/obligatoriedad ayudan al selector, no autorizan la escritura.

PATCH implementado: `/api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/{idDocumento}`. Adaptar el contexto del listado a su body estricto:

| Campo | Adaptación |
|---|---|
| Ruta `idDocumento` | ID positivo real del gabinete; no RowId visual ni ID de inventario. |
| `Contexto` | WORKFLOW o RADICACION, según contexto acreditado. |
| `NombreGabinete` | Gabinete canónico. |
| `IdTipologiaDocumental` | Siempre presente: entero positivo canónico o null explícito de retirada. No cero/-1, número como string u omisión. |
| `IdTareaWf` | Adaptar `IdTareaWorkflow`; positivo de 64 bits en WF; omitir en RA. |
| `IdRutaWf` | Adaptar `IdRutaWorkflow`; opcional positivo de 32 bits en WF; omitir en RA. |
| `Radicado` | Obligatorio RA; en WF opcional y coherente con la tarea. |
| `Tipo` | Opcional entrante/saliente en RA; omitir en WF. |

No reenviar todo DocumentContext ni DocumentActionsVersion, WorkflowAccessMode, VersionContrato, SourceModule, ResolutionSource, clasificación, usuario, claims o permisos al PATCH. Su convertidor rechaza propiedades ajenas. La presencia de un resolutor PR/DA/MIG o el modo GR no amplían ese escritor; no convertir GR en RA para sortear un rechazo.

Separar selección inicial, nueva selección, cancelación, omisión y retirada explícita. Confirmar después de seleccionar. Usar la respuesta persistida PascalCase (`IdDocumento`, `NombreGabinete`, `Contexto`, `IdRegistroProduccionDocumental`, `CambioAplicado`, `Clasificacion`); HTTP 200 con CambioAplicado=false es no-op válido. Con retirada, conservar null explícito de ID/descripción. No fabricar clasificación desde lo enviado.

Tras resultado confirmado, refrescar solo el contexto originador preservando tarea/selección/filtros válidos; si el documento deja de cumplir un filtro, reconciliar con el servidor. No reasignar tarea ni cambiar propietario. PATCH con resultado incierto no se reintenta automáticamente; informar y reconciliar por lectura compatible sin indicar éxito no acreditado.

## 5. DESTINOS DE LAS DEMÁS OPCIONES

| Opción | Integración acreditada y límite |
|---|---|
| Eliminar | DELETE `/api/gestor-documental/eliminar-documento/{idAlmacen}` y cliente existente. Conservar confirmación, guard y errores; el ejecutor revalida. No ampliar su catálogo por tener resolutores nuevos. |
| Firma digital | GET `/api/gestor-documental/documentos/{idArchivo}/firma-electronica` consulta estado; no ejecuta firma con certificado. El módulo debe aportar/verificar su ejecutor; no inventar certificados, formulario o URL de firma. |
| Versiones | No se acreditó una API moderna de historial/restauración/eliminación. Conservar despacho a su módulo; no fabricar versiones ni sustituirlas por backups o versiones del editor. Restaurar/eliminar versiones no son entradas del listado. |
| Reemplazo | Existen endpoints PDF `/api/gestor-documental/documentos/reemplazopdf` y `/api/gestor-documental/documentos/reemplazopdf/paginas-anotadas`; no representan reemplazo genérico. Antes de conectarlos exigir evidencia de la dependencia H03 del ejecutor. No modificar almacenamiento ni atribución del propietario desde React. |

Una autorización/denegación, selección, restricción o validación propia corresponde a cada módulo. No reconstruir maestros o elegibilidad usando datos del listado. Si un destino adicional ya existe en el repo/entorno al ejecutar este prompt, inspeccionar su contrato real y documentar la evidencia antes de conectarlo; no tratar la exploración antigua como prueba de implementación.

## 6. CONTEXTO, ERRORES Y CONCURRENCIA

Mantener guards de cambios pendientes, visor, selección y navegación. Al cambiar tarea/origen/documento/contexto, cancelar lecturas anteriores o descartar respuestas obsoletas y configuración incompatible. Evitar envíos duplicados desde UI; no prometer idempotencia no acreditada. Una respuesta tardía o resultado incierto no puede alterar otra tarea ni crear persistencia optimista falsa.

Tipo de cambio: frontend, consumo/presentación de contratos existentes. Este prompt no modifica API, controllers, persistencia, middleware o contratos de error backend. Aplicar al consumidor [ERR-01 a ERR-08](../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md): conservar `errors[].Code`, `errors[].UserMessage`, significado de `message`, HTTP de cada fachada/ejecutor y `meta.RequestId`. No sustituir causa pública disponible por un mensaje genérico.

Preservar y presentar de forma segura, según los componentes del proyecto, `meta.Metadata.Stage`, `Operation`, `TechnicalCode`, `TechnicalDetail` cuando estén disponibles; pueden ser null. Mostrar mensaje funcional y correlación. La metadata debe ser observable en Network; no prometer console automático sin implementar su tratamiento seguro. No mostrar excepción cruda, SQL, rutas, trazas, secretos o contenido documental; no registrar JWT/passwords/connection strings.

Comprobar validación, 401/403, conflicto, no encontrado, error técnico, red, cancelación y resultado incierto. No interpretar todo fallo como permiso denegado. El no-op 200 y el listado vacío 200 son resultados válidos. La evidencia de causa/sanitización/correlación backend y Production está en SCRUM-503/025 y `architecture-review.json.apiErrorReview`; renderizar campos no acredita esas garantías. Informar diferencias de contrato con versión y evidencia sanitizada, sin migrar APIs existentes.

## 7. PRUEBAS OBLIGATORIAS Y CRITERIOS DE ACEPTACIÓN

Usar scripts/herramientas reales del repo React; ejecutar build, tipos, pruebas unitarias/focales y pruebas de componentes/adaptadores pertinentes. Reutilizar tests de queryPlan, table.mapper, datasource, servicio y controller hook antes de añadir casos del comportamiento nuevo. No crear tareas CI por este prompt ni ejecutar runners históricos automáticamente.

| Caso | Evidencia exigida |
|---|---|
| Negociación | Ausente/1 compatible; 2 con contrato ampliado; versión no soportada/error respetados. |
| Menú | Cinco IDs/textos/orden operacionales, solo versiones en Consulta; sin grupos o entradas adicionales. |
| CanDelete=false | ID/gabinete/origen/contexto y otras cuatro opciones conservados; guard DELETE compatible. |
| Referencias | WF/RA conservados; PR/DA/MIG sin radicado obligatorio ficticio; IDs unsigned string sin pérdida de precisión. |
| Configuración | IncludeConfig true/false, cambio de contexto, filtros/orden/página y aliases coherentes. |
| Despacho | Handlers explícitos; Request plano y DocumentContext conservados; sin fallback genérico o éxito inventado. |
| Tipología | GET/PATCH exactos, selección/null/cancelación/no-op, error real y clasificación persistida; no ampliar contextos de escritura. |
| Ejecutores pendientes | Ausencia de conexión identificada; no acreditar firma/versiones/reemplazo con mocks o menú visible. |
| Concurrencia | Respuesta tardía no altera otro contexto; guards/visor intactos; escritura incierta sin reintento automático. |
| Errores | HTTP/códigos/UserMessage/requestId y diagnóstico seguro preservados; sin secretos. |

Las E2E de navegador serán reales y se ejecutarán con supervisión del usuario. Antes de mutar, acordar entorno, identidad, documentos, operación permitida y efectos esperados; verificar y registrar resultado obtenido. Hacer inventario local E2E, reutilizar el arnés existente y revisar `Tools/e2e-agent/` si se utiliza el coordinador; registrar justificación de una alternativa propia del repo React. Los datos 029 solo acreditan consultas de lectura: no reutilizarlos como autorización para borrar, firmar o reemplazar. Una aprobación antigua de un fixture no se convierte en permiso genérico de mutación.

Separar pruebas con dobles de integración backend y navegador real. Tipología no se cierra solo con mocks ni con el PASS histórico SCRUM-500. Ejecutar el recorrido real con el usuario cuando estén disponibles entorno/datos/autorización; una falta real de esos elementos queda pendiente y no se declara PASS. No exigir para este listado pruebas nuevas de políticas de expediente, niveles o maestros de módulos ajenos.

## APLICABILIDAD DEL CONTRATO DE ERRORES

Tipo: frontend. Alcance: consumo, mapeo y presentación de contratos ya implementados. Sin modificar código, funciones o métodos backend. No se crean APIs ni se modifica el contrato/manejo de errores del servidor; las obligaciones ERR del consumidor y la evidencia backend están identificadas en el apartado 6. La presencia de rutas HTTP o referencias arquitectónicas no cambia esta aplicabilidad.

## DOCUMENTACIÓN TÉCNICA

Ubicar documentación existente y actualizar documentación existente afectada del frontend, enlazar antecedentes y crear una carpeta propia del SCRUM frontend real según las normas del repo React. La referencia del coordinador es `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`: es una plantilla, no autoriza crear SCRUM-000 ni reorganizar React. Enlazar contrato/guía vigentes de SCRUM-405/SCRUM-503 en lugar de acumular cambios nuevos en la carpeta original. Registrar archivos, commits reales frontend/backend, entorno, contratos, comandos/resultados y conexiones pendientes por acción. No atribuir despliegue a un commit ni a capturas.

Documentar `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `05-Pruebas.md`, contrato consumido y guía de integración, o sus equivalentes locales existentes. Describir funciones, parámetros, retorno y errores de los componentes afectados. Relacionar flujos de menú, contexto y adaptadores con código real; los diagramas backend ya disponibles son `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md` y `Diagramas/04-Clases.md` de SCRUM-503. No confundirlos con diagramas de una implementación React aún no realizada.

Aplicar [DOC-01 a DOC-08](../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) donde se adopte la política, diferenciando cobertura C#/Roslyn de verificaciones TypeScript/React. [LEG-01 a LEG-08](../../Core/REGLA-LEGIBILIDAD-METODOS.md) aplica a C# productivo; este prompt no modifica C# ni ordena traducir identificadores públicos React. Las instrucciones del [coordinador](../../../../AGENTS.md) no se heredan automáticamente en React o repos hermanos; aplicar sus instrucciones propias y trasladar ERR/LEG/DOC explícitamente cuando corresponda al alcance.

## ENTREGABLE FINAL

Entregar menú/contexto integrados, estado real de los cinco handlers, tipología WF/RA implementada/probada cuando se certifique su ejecución real, compatibilidad anterior y evidencia de concurrencia/errores. Identificar claramente módulos ejecutores y E2E de navegador aún pendientes. No declarar firma, historial, restauración/eliminación de versiones o reemplazo completos porque el listado publique sus descriptores. La revisión textual de este prompt no certifica frontend, API desplegada o pruebas funcionales.
