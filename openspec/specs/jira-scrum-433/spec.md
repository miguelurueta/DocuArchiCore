# jira-scrum-433 Specification

## Purpose
Definir la indexacion durable y autorizada del contexto documental de solicitudes mediante los workers OCR/Office existentes, conservando compatibilidad, trazabilidad de paginas, reconciliacion y evidencia real de validacion.
## Requirements
### Requirement: Indexacion fuera de HTTP con admision durable
El sistema MUST preparar asociaciones de una solicitud mediante proceso de fondo durable, autorizado y reanudable; no abrir originales, calcular hashes de contenido, ejecutar OCR/parsers ni iniciar tareas olvidadas desde el indexador o la lectura HTTP. La identidad comun puede derivarse mediante la utilidad existente sin leer contenido.

#### Scenario: Lectura online de una solicitud sin extraccion
- **WHEN** se consulta el endpoint existente de SCRUM-431
- **THEN** conserva su contrato y no admite trabajos de indexacion/OCR implicitamente

#### Scenario: Recuperacion tras reinicio
- **WHEN** un trabajo admitido se interrumpe antes o despues del commit
- **THEN** se recupera desde estado durable y revalida actor y ambito sin persistir tokens ni duplicar la extraccion comun

### Requirement: Resolucion autorizada y listado reutilizado
El indexador MUST resolver Radicacion, Workflow y referencia opcional de respuesta mediante persistencia y autorizacion del servidor, y usar ListaDocumentosRadicadosRepository.SolicitaDocumentosRelacionadosAsync con request legacy construido desde gabinete/campo/radicado efectivos, filtros y paginacion. IdRespuestaRadicado MUST permanecer opcional. La aclaración del usuario permite mapear IdSolicitud interno nullable a ID_RESPUESTA_RADICADO únicamente cuando la fila quedó acreditada; no es un parámetro nuevo ni obligatorio.

#### Scenario: Solo tarea Workflow
- **WHEN** una entrada interna aporta solo tarea y el servidor puede acreditar identidad y ruta
- **THEN** obtiene relacion y gabinete persistidos y aplica asignacion/estado/ACL antes de listar, sin debilitar el contrato HTTP previo

#### Scenario: Referencia opcional de respuesta
- **WHEN** se acredita una fila de ra_respuesta_radicado
- **THEN** conserva ID_RESPUESTA_RADICADO en IdSolicitud interno; RA/WF sin esa referencia continúan con null, y una referencia inválida conserva su rechazo funcional

#### Scenario: Fallo de resolucion o listado
- **WHEN** falta gabinete/campo acreditado o falla el listado o retorna data null
- **THEN** conserva la causa disponible y no guarda un inventario completo vacio ni continua con un gabinete del cliente

### Requirement: Resultados y preparacion pertenecen al nucleo comun
El indexador MUST consumir identidad, version del conjunto completo, disponibilidad, motivo seguro y referencias OCR/Office acreditadas por el nucleo. MUST NOT crear referencias locales que aparenten resultados reales, copiar texto autoritativo ni usar disponibilidad candidata como prueba de vigencia. Si falta contrato comun, la integracion MUST permanecer pendiente y la base habilitada debe identificarse y probarse separadamente.

#### Scenario: Resultado vigente con disparo deshabilitado
- **WHEN** existe un resultado vigente autorizado y la politica de disparo esta deshabilitada
- **THEN** reutiliza referencias sin crear otro trabajo

#### Scenario: Sin resultado y politica habilitada
- **WHEN** falta resultado vigente y el nucleo autoriza preparacion
- **THEN** se asocia al trabajo comun existente o admite una unica preparacion durable idempotente, sin ejecutar OCR en el indexador

#### Scenario: Sin resultado y politica deshabilitada
- **WHEN** falta resultado vigente y la politica no permite disparar
- **THEN** registra excluded con motivo controlado, sin job ni pending indefinido

#### Scenario: Conjunto parcialmente preparado
- **WHEN** algun archivo requerido no tiene resultado vigente listo
- **THEN** conserva cobertura real parcial y no declara ready completo por el texto de un solo archivo

### Requirement: Trazabilidad de pagina real de los fragmentos OCR
El sistema MUST conservar la página física acreditada por el productor OCR desde la extracción hasta ra_ocr_text_chunk.page_number, la referencia común y ra_contex_solic_document_fragment.page_number. La numeración conocida MUST comenzar en uno; un chunk MUST NOT mezclar páginas conocidas ni deducir su página de chunk_index, del orden de selección o de la paginación HTTP. Una página realmente desconocida MUST permanecer null. Esta obligación corresponde a la tarea 9.13; no se ejecuta OCR ni se reconstruye la página desde el indexador.

#### Scenario: Documento de una pagina acreditada
- **WHEN** el productor acredita que el texto procede de la primera y única página física
- **THEN** los chunks de esa página y sus referencias comunes/asociadas conservan page_number=1, sin asignarlo como valor predeterminado para otros documentos

#### Scenario: Varias paginas y fragmentacion
- **WHEN** un documento tiene varias páginas, una vacía intermedia y varias particiones de texto en otra página
- **THEN** cada chunk conserva la página física de origen, el solapamiento permanece dentro de esa página y la ausencia de texto no desplaza la numeración posterior; se mantiene la semántica documentada de char_start/char_end y del orden de chunks

#### Scenario: Pagina no acreditable o resultado historico
- **WHEN** el productor o un resultado histórico no aporta procedencia de página fiable
- **THEN** mantiene null sin inventar una página ni alterar silenciosamente el histórico; cualquier reprocesamiento respeta el contrato de identidad/versionado del núcleo común

#### Scenario: Evidencia de pagina sobre datos reales
- **WHEN** se valida la tarea 9.13 mediante regresión, aceptación y el E2E existente extendido
- **THEN** se comprueba la página real en la tabla OCR, el lector común y el índice junto con texto/versiones/referencias, conservando entradas/salidas y SQL antes/después; el PASS anterior de texto y referencias no acredita este requisito

### Requirement: Reconciliacion paginada sin perdida de asociaciones
La persistencia MUST mantener una asociacion actual unica por contexto/documento con version/extraccion/referencias actualizadas atomicamente, auditoria, revision optimista y checkpoint. Una pagina MUST NOT considerarse inventario completo ni desvincular documentos de paginas anteriores. Los limites MUST ser explicitos y probados, sin acumulacion ilimitada.

#### Scenario: Segunda pagina o inventario interrumpido
- **WHEN** hay varias paginas o falla una lectura durante el barrido
- **THEN** no se desvinculan asociaciones que aun no fueron recorridas y el checkpoint conserva el ultimo avance confirmado

#### Scenario: Inventario superior al limite actual
- **WHEN** hay 201 documentos frente al limite inicial de 200 de SCRUM-432
- **THEN** el contrato final de reconciliacion procesa paginas con semantica probada o rechaza el presupuesto antes de mutar, sin truncar y marcar completo

#### Scenario: Evento antiguo o duplicado
- **WHEN** llega una notificacion duplicada o de version anterior
- **THEN** consulta vigencia upstream y controla revision antes de escribir, sin restaurar fuentes obsoletas ni duplicar eventos

### Requirement: Autorizacion y cobertura vigentes
El sistema MUST revalidar permisos y pertenencia, invalidar reemplazos/borrados/desvinculaciones y mantener contadores exclusivos. Un error individual permitido MUST conservar causa segura sin romper el resto; un fallo global de autorizacion o listado MUST NOT convertirse en empty.

#### Scenario: Revocacion con resultado retenido
- **WHEN** el documento deja de estar autorizado aunque siga existiendo una extraccion
- **THEN** impide exposicion de metadata/texto/referencias restringidas y reconcilia la asociacion vigente

#### Scenario: Documento compartido por solicitudes
- **WHEN** dos solicitudes autorizadas incluyen la misma identidad y version
- **THEN** conservan asociaciones independientes y reutilizan una extraccion; identidades de otro ambito/gabinete permanecen aisladas

### Requirement: Evidencia real y compatibilidad
La entrega MUST ejecutar regresion y aceptacion propias y reutilizar o extender runners E2E existentes con DB y nucleo/worker reales cuando la dependencia este disponible. MUST conservar comandos, entradas/salidas sanitizadas y tablas antes/despues; ejemplos y dobles no acreditan E2E. MUST ejecutar CI remota en cada repo con codigo y reconstruccion inmutable antes de merge. El usuario aplica cualquier SQL necesario.

#### Scenario: Dependencia o lectura HTTP preparada ausente
- **WHEN** no esta integrado el recorrido comun o el lector HTTP de las fases posteriores
- **THEN** identifica exactamente la prueba pendiente y no declara E2E completo aprobado ni inventa otro endpoint

#### Scenario: Revision interna de errores
- **WHEN** se implementan servicios internos sin modificar API
- **THEN** prueba causa/cancelacion/sanitizacion aplicables y declara alcance ERR justificado; si cambia HTTP exige ERR-01..08 con pruebas serializadas, correlacion, Production y compatibilidad

### Requirement: Perfiles del procesador correspondiente con compatibilidad OCR
La preparación, admisión, recuperación, política administrativa y despacho MUST seleccionar y validar el catálogo correspondiente al formato. DOC y formatos Office soportados MUST usar perfil/motor Office; PDF e imágenes MUST conservar el comportamiento y huella OCR existentes. La clave explícita incompatible MUST NOT sustituirse silenciosamente por otro perfil. No crear perfiles OCR ficticios para Office.

#### Scenario: Office autorizado con perfil configurado
- **WHEN** el contexto autorizado incluye un DOC y la política selecciona su perfil Office activo
- **THEN** registra preparación durable, conserva perfil/motor/versionado Office y crea el hijo con esa misma configuración sin ejecutar extracción dentro del HTTP online

#### Scenario: Perfil o motor modificado durante despacho
- **WHEN** cambia la configuración que afecta extracción o se desactiva el perfil/motor antes de confirmar un hijo
- **THEN** el bloqueo, huella y revisión impiden confirmar una configuración obsoleta y conservan los jobs/snapshots ya confirmados para reconciliación

#### Scenario: Compatibilidad de OCR e intenciones anteriores
- **WHEN** se consulta, admite o recupera una intención OCR histórica sin discriminador de procesador
- **THEN** conserva JSON, huella OCR, identidad, códigos y referencias existentes sin migrar registros por suposición

#### Scenario: Aceptacion Office de datos existentes
- **WHEN** se valida la corrección autorizada de9.8
- **THEN** reutiliza el runner509/433 con8019 y login normal, acredita extracción Office real, texto/referencias e índice, verifica replay y reutilización con política apagada, y conserva originales/permisos/asignaciones y evidencia de cleanup

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-433.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-433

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

### Requirement: Campos validos de la fuente de respuesta
La lectura de ra_respuesta_radicado MUST usar solo identificador de respuesta, radicado, responsable y area. MUST NOT seleccionar ni consumir ID_RUTA_WF, ID_TAREA_WF, GABINETE o ID_IMAGEN como metadata del contexto. Las referencias Workflow MUST provenir de la entrada acreditada y el gabinete del resolutor canonico, conservando autorizacion, revalidacion y errores compatibles.

#### Scenario: Metadata legacy de respuesta descartada
- **WHEN** una fila contiene ruta/tarea/gabinete/imagen legacy contradictorios y la entrada RA/WF puede acreditarse
- **THEN** esos cuatro campos no intervienen en resolucion, filtrado, identidad o revalidacion; el servicio conserva coherencia de radicado, propiedad y permisos del origen

#### Scenario: Referencia de respuesta sin Workflow explicito
- **WHEN** se acredita la respuesta y no se aportan ruta/tarea Workflow explicitas
- **THEN** se usa Radicacion autorizada para resolver gabinete; una denegacion conserva su error y no dispara otro camino ni OCR

### Requirement: Transporte íntegro del plan de CI

El flujo MUST transportar el plan normalizado completo entre jobs sin exceder el presupuesto de outputs, conservando la unidad inmutable, las siete revisiones, perfiles, comprobaciones y artefacto JSON original. El consumidor MUST mantener compatibilidad con planes Base64 anteriores. Esta corrección no modifica los gates de validación ni añade validación documental local al CI.

#### Scenario: Plan extenso con documentación y evidencias
- **GIVEN** un plan normalizado cuya representación Base64 sin comprimir supera el límite de outputs observado
- **WHEN** el detector lo codifica mediante el transporte gzip y el consumidor lo decodifica
- **THEN** el JSON completo es idéntico, las rutas y requiredChecks se conservan y la unidad puede reconstruirse con las mismas siete revisiones

#### Scenario: Compatibilidad del consumidor anterior
- **WHEN** el consumidor recibe el formato Base64 anterior sin prefijo gzip
- **THEN** recupera el mismo JSON y aplica las comprobaciones existentes de estado, ejecución pesada y unidad

#### Scenario: Transporte comprimido inválido
- **WHEN** se recibe un payload gzip malformado
- **THEN** la operación rechaza el transporte explícitamente y no produce un plan aceptado

