# jira-scrum-503 Specification

## Purpose
TBD - created by archiving change scrum-503-p-be-actualizar-listado-documental-permi. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-503.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-503

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Legibilidad de metodos afectados
Los metodos C# nuevos o modificados MUST cumplir LEG-01..08 de Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md: nombres descriptivos en espanol, XML util y revision semantica con evidencia vigente; incluir la norma en traspasos a repos hermanos.

#### Scenario: Validacion previa a publicacion
- **WHEN** se revisa la implementacion para publicar
- **THEN** se valida codigo afectado y codeReadabilityReview por miembro/hash, sin aprobar significado solo por etiquetas XML ni renombrar codigo historico intacto

### Requirement: Validacion documental local al cierre
El cierre MUST aplicar DOC-01..08 de Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md contra codigo, diagramas requeridos, inventario y casos de uso existentes, conservando CI sin tareas nuevas.

#### Scenario: Documentacion incompleta antes de publicar
- **WHEN** falta un diagrama, simbolo, firma, inventario o evidencia local vigente
- **THEN** corregir la documentacion y ejecutar el control local antes de publicar; no declarar fidelidad completa solo por correspondencia estructural

### Requirement: RQ-01 Aislamiento del contexto autorizado
El listado MUST conservar su predicado canónico de servidor en filas y total. StructuredFilters/casing/aliases MUST NOT sustituirlo. Mantener DapperCrudEngine/QueryOptions y documentsOnly.

#### Scenario: Filtro cambia ENLASE
- **WHEN** el cliente intenta consultar otro radicado del mismo gabinete
- **THEN** filas y total permanecen en el contexto acreditado, probado con MySQL aislado

### Requirement: RQ-02 Identidad independiente de borrado
Cada fila MUST conservar ID de almacenamiento, gabinete, origen y referencias de contexto aplicables aunque CanDelete=false. RowId visual/inventario/editor MUST NOT sustituir documento. DocumentContext es referencia, no autorización transferida.

#### Scenario: Documento no eliminable
- **WHEN** CanDelete=false en una fila autorizada
- **THEN** SOURCE_MODULE/Meta.SourceModule y contexto aplicable siguen disponibles para las otras acciones

### Requirement: RQ-03 Menú de cinco opciones
El menú operativo MUST contener únicamente cinco entradas directas, en orden: Eliminar documento, Cambiar tipología, Firma digital, Versiones del documento, Reemplazar documento, con ActionIds eliminar_item/cambiar_tipologia/firmar_documento/ver_versiones/reemplazar_documento.

#### Scenario: Configuración del menú
- **WHEN** se serializa el menú ampliado
- **THEN** MenuActions contiene cinco entradas planas y documento_menu.menuItems las referencia en el mismo orden, sin grupo avanzado ni Ver documento

### Requirement: RQ-04 Compatibilidad Dynamic UI
El contrato MUST conservar AppResponses, tabla directa operacional, Id/RowId, Values/Cells, IncludeConfig y paginación. MUST NOT agregar una matriz DocumentActions ni estados de permiso/elegibilidad/conexión. UserClaims MUST NOT ampliarse para reconstruir políticas de módulos.

#### Scenario: Respuesta con y sin configuración
- **WHEN** se consulta con IncludeConfig=true o false
- **THEN** se mantiene tabla directa o TableId/Rows/Pagination respectivamente y el mismo contexto, sin capacidades adicionales

### Requirement: RQ-05 Autorización a cargo de cada módulo
Cada módulo de destino MUST validar sus permisos/contexto/restricciones según su contrato. El listado MUST validar su acceso/aislamiento propio y MUST NOT sustituir a firma/versiones/reemplazo con evaluadores nuevos de acción. React MUST NOT deducir autoridad de la presencia del menú.

#### Scenario: Acción visible sin autorización de ejecución
- **WHEN** el usuario invoca una entrada del menú
- **THEN** el módulo correspondiente revalida y puede denegar sin aceptar flags/permisos transferidos por el listado

### Requirement: RQ-06 Propiedad y maestros internos al módulo
Actor, propiedad y maestros MUST acreditarse en el servidor de cada módulo. El listado MUST NOT exponer propietarios/maestros como flags de autorización ni transformarlos en decisiones ejecutables.

#### Scenario: Referencia manipulada
- **WHEN** el cliente altera IDs o información de propiedad antes de invocar el módulo
- **THEN** el módulo vuelve a acreditar pertenencia/autorización y el menú no sirve como prueba de permiso

### Requirement: RQ-07 Listado como lectura
Listar/armar menú MUST ser lectura. MUST NOT invocar PATCH, preparadores transaccionales, SQL/XML/archivo/auditoría de mutación para evaluar opciones. Tipología conserva sus validaciones propias.

#### Scenario: Construcción del menú
- **WHEN** se consulta una lista de documentos
- **THEN** no se invoca el escritor/preparador de tipología ni módulos ejecutores

### Requirement: RQ-08 Integración exacta de tipología
El handler MUST adaptar documento/contexto al PATCH exacto SCRUM-500 con IdTipologiaDocumental presente positivo/null y referencias WF/RA permitidas. MUST NOT enviar props del listado/claims ni ampliar GR/otros módulos por inferencia.

#### Scenario: Confirmación de selección
- **WHEN** el usuario selecciona tipología y confirma
- **THEN** el módulo recibe ID canónico y body permitido, conserva no-op/null/error y refresca el contexto originador

### Requirement: RQ-09 Acuerdos y estructuras conservados
Q-01..Q-05 MUST conservarse: resolutores propios, regla RA actual, firma propia, RBAC diferido e historial propio. Las nueve columnas aprobadas y aplicadas MUST NOT eliminarse ni repetir ALTER por esta corrección. Su validación/consumo corresponde a los módulos, no a una matriz de respuesta del listado.

#### Scenario: Corrección de alcance
- **WHEN** se retiran capacidades adicionales del contrato
- **THEN** no se borran acuerdos/columnas, no se conceden permisos ni se crea una administración nueva

### Requirement: RQ-10 Despacho sin éxitos falsos
Las entradas nuevas MUST despacharse a sus handlers/módulos y MUST NOT caer por defecto en /action. Un módulo pendiente MUST NOT recibir URL inventada ni simular persistencia. Agregar MUST NOT anunciar added sin alta.

#### Scenario: Destino no integrado
- **WHEN** un ActionId nuevo carece de handler/transporte real
- **THEN** no se ejecuta fallback de escritura ni se presenta éxito; el pendiente pertenece a su integración de módulo

### Requirement: RQ-11 Errores HTTP compatibles
Las fronteras afectadas MUST cumplir ERR-01..08: causa disponible, sanitización antes de truncar, requestId/correlación y Production. HTTP/Code/message existentes MUST conservar compatibilidad verificada en respuestas serializadas.

#### Scenario: Fallo técnico de consulta
- **WHEN** Repository falla con o sin excepción
- **THEN** la causa disponible se preserva de forma sanitizable y se publica diagnóstico seguro compatible sin SQL/secretos/rutas/datos privados

### Requirement: RQ-12 Evidencia y límites
La entrega MUST separar inspección/ejemplos/dobles/pruebas reales y conservar evidencia propia. React sigue separado. E2E reales MUST ejecutarse con supervisión y datos/entorno acordados. Almacenamiento/DELETE MUST conservar sus políticas.

#### Scenario: Revisión de aceptación
- **WHEN** solo existe video del menú o JSON ficticio
- **THEN** no se declara acción ejecutada ni E2E PASS, y quedan pruebas/runtime pendientes

### Requirement: RQ-13 Resolutores propios aprobados
El listado compartido MUST incorporar PR/DA/MIG con referencias persistidas verificadas sin módulos completos nuevos. Producción utiliza el contexto con expediente de su módulo de origen; las validaciones de negocio y de permisos de cada módulo MUST permanecer allí. El listado conserva autenticación, aislamiento y controles existentes, sin añadir evaluadores de esas políticas. Conservar WF/RA/CONSULTA y alias PRODUCCION bajo RADICACION. No fabricar radicado de MIG ni usar creador como ACL.

#### Scenario: Origen sin radicado
- **WHEN** un origen acreditado no posee relación de radicado
- **THEN** usa referencia persistida propia sin relajar ENLASE de WF/RA ni conceder acceso por identificar el registro

#### Scenario: Producción con contexto de expediente
- **WHEN** el módulo de Producción solicita el listado para su contexto con expediente
- **THEN** el resolutor identifica las referencias persistidas correspondientes y devuelve datos y descriptores del menú, manteniendo aislamiento y controles existentes sin duplicar reglas del módulo

#### Scenario: Escenario sin expediente atribuido por error a Producción
- **WHEN** se revisa la cobertura de Producción
- **THEN** no se exige admitir su consulta sin expediente ni definir un permiso nuevo para ese supuesto; las reglas de expediente y de ejecución de acciones corresponden al módulo de origen

### Requirement: RQ-14 Versiones dentro de su módulo
El menú raíz MUST mostrar Versiones del documento como única entrada de versiones. Consulta, selección, restauración y eliminación de versiones MUST resolverse dentro de ese módulo con sus contratos/permisos.

#### Scenario: Apertura de versiones
- **WHEN** se selecciona ver_versiones
- **THEN** se encamina al módulo y no aparecen restaurar_version/eliminar_version como entradas adicionales del listado

### Requirement: RQ-15 Restricciones y maestros por operación
Firma/versiones/reemplazo MUST validar dentro de su módulo estados, propiedad y maestros independientes. La simplificación del listado MUST NOT relajar esas políticas ni considerar una opción visible como concesión. H03 sigue requerido antes de conectar reemplazo real.

#### Scenario: Reemplazo solicitado
- **WHEN** el módulo recibe documento/contexto desde el listado
- **THEN** revalida su autoridad y condiciones; el listado no transfiere Authorized/CanExecute ni uso maestro como prueba

### Requirement: RQ-16 Negociación técnica del menú
DocumentActionsVersion opcional MUST conservar ausente/1 como recorrido anterior y 2 como menú ampliado preparado para handlers. ResponseVersion/Metadata identifican versión, sin ActionsConfigKey ni significado de permisos. Versiones no soportadas MUST usar validación compatible de su fachada.

#### Scenario: Versión no soportada
- **WHEN** el request operacional solicita DocumentActionsVersion=3
- **THEN** retorna HTTP 400 con GD_OPERATIONAL_DOCUMENT_LIST_INVALID_REQUEST y campo DocumentActionsVersion antes de consultar

### Requirement: RQ-17 Consumidor y payloads planos
El traspaso FE MUST definir menú/dispatch/contexto sin matriz nueva de permisos. Eliminar conserva Request ID_ALMACEN/IdAlmacen/gabinete/SourceModule; otros usan ID/IdDocumento/gabinete y contexto conservado. El frontend MUST mantener handlers/confirmaciones/errores de módulos e impedir reconciliar otra tarea.

#### Scenario: Click en una opción
- **WHEN** el usuario selecciona una entrada del menú corregido
- **THEN** el handler recibe referencias canónicas, llama a su módulo y preserva respuesta/error/contexto originador sin inferir permisos

