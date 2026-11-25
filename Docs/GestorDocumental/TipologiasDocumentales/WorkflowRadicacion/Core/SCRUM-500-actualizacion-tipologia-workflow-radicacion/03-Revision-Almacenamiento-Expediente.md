# Revisión del almacenamiento al incorporar al expediente — SCRUM-500

Estado: inspección del código existente y ejecución focal de pruebas locales. No se modificó código de almacenamiento ni se ejecutaron operaciones contra documentos o bases reales. Esta revisión aporta contexto al diseño de actualización de tipología; no cierra P-06.

Restricción posterior D-16: el usuario excluyó cualquier modificación de almacenamiento. Los hallazgos de este documento son evidencia de revisión y no una lista de reparaciones autorizadas para SCRUM-500. La propuesta de actualización debe respetar ese límite.

## Alcance y antecedentes

Recorrido revisado: Controller de almacenamiento, AlmacenarDocumentoUseCase, DocumentStorageOrchestrator, StorageTransactionCoordinator, servicios/repositorios de expediente e índice, fase física, escritor XML, compensación y admisión al procesamiento. Se inspeccionaron modelos/DTOs y cuatro clases de pruebas focales. Fuentes, commits y hashes en [24-fuentes-revision-almacenamiento.json](Evidencias/24-fuentes-revision-almacenamiento.json); resultados en [25-pruebas-revision-almacenamiento.json](Evidencias/25-pruebas-revision-almacenamiento.json).

Antecedentes contrastados con el código:

- [SCRUM-185 — Implementación XML índice](../../../../AlmacenamientoDocumental/StorageEngine/SCRUM-185-Implementacion-Detallada-XmlIndiceExpediente.md): documenta expresamente que el fallo del índice XML no bloquea el almacenamiento principal.
- [SCRUM-193 — Compensación DB](../../../../AlmacenamientoDocumental/StorageEngine/SCRUM-193-Arquitectura-Compensacion-DB-Fallo-Fisico.md): describe compensación después del commit ante excepción física.
- [PROMPT-04 de actualización](../../../../../Architecture/GestorDocumental/TipologiasDocumentales/Core/SCRUM-PENDIENTE-actualizacion-tipologia-documental/PROMPT-04-API-Workflow-Radicacion-Y-Componentes-Comunes.md): exige modificar el nodo existente y no declarar éxito completo con consistencia sin acreditar. Esa obligación del cambio nuevo difiere del comportamiento de almacenamiento anterior.

Fuera de alcance: modificación del contrato existente de almacenamiento, ejecución HTTP autenticada, carga, pruebas contra el origen, recuperación tras apagado real y corrección general del legado. La inspección de procesamiento se limita a determinar si reconcilia el índice XML del expediente; no certifica todo OCR/Office.

## Secuencia real

| Paso | Componente | Efecto observado |
|---|---|---|
| 1 | AlmacenarDocumentoUseCase | Valida, construye contexto y, cuando aplica el proveedor de índices, incorpora el expediente resuelto |
| 2 | DocumentStorageOrchestrator | Valida, analiza archivos, reserva identidad y prepara admisión de procesamiento cuando está habilitada |
| 3 | DocumentStorageOrchestrator.ResolveExpedienteLock | Adquiere SemaphoreSlim estático por ID de expediente; abarca transacción y fase física, hasta el finally |
| 4 | StorageTransactionCoordinator.ExecuteAsync | Abre transacción Serializable; inserta gabinete e inventario; actualiza expediente/unidad, metadatos e índice SQL; agrega relaciones/logs aplicables |
| 5 | ExpedienteUnidadLegacyService | Bloquea expediente, exige ESTADO_EXPEDIENTE=1 y suma folios electrónicos; conserva estado_expediente_electronico para decidir el XML |
| 6 | TryInsertIndiceElectronicoAsync | Si corresponden inventario/opción/expediente, bloquea expediente FOR UPDATE, calcula orden/páginas, actualiza contadores e inserta ra_cert_indice_expediente |
| 7 | StorageTransactionCoordinator | Confirma SQL antes de retornar a la fase física; ante excepción intenta rollback y conserva fallo secundario |
| 8 | StoragePhysicalPhaseExecutor | Copia archivo, escribe XML propio del documento y luego intenta actualizar el XML índice del expediente |
| 9 | ExpedienteIndiceXmlService/Writer | Si aplica XML, resuelve ruta, construye modelo y agrega DocumentoIndizado al archivo existente mediante temporal y File.Replace |
| 10 | Orquestador / caso de uso / Controller | Exige estado físico Completed e ID positivo, construye el DTO y devuelve success=true/HTTP 200 si no salió una excepción |

La reserva de identidad precede a la transacción documental. Los bloqueos SQL terminan al commit; el SemaphoreSlim del orquestador continúa durante la fase física, pero su diccionario es local al proceso. El escritor tiene además un semáforo local por ruta. No se observa exclusión compartida entre procesos o con escritores legacy.

## Cuándo escribe el XML índice

ExpedienteIndiceXmlService no escribe en todos los casos con expediente:

| Condición | Resultado |
|---|---|
| ExpedienteUnidadResult.TieneExpediente no es true | NO_EXPEDIENTE; no escribe |
| IdRegistroProduccionDocumental ausente/no positivo | NO_REGISTRO_PRODUCCION; no escribe |
| EstadoExpedienteElectronico distinto de 2 | NO_EXPEDIENTE_ELECTRONICO_LEGACY; no escribe |
| Condiciones anteriores satisfechas | Resuelve ruta y ejecuta writer; exige archivo existente |

ESTADO_EXPEDIENTE=1 (disponibilidad) y estado_expediente_electronico=2 (aplicabilidad XML en este flujo) son controles diferentes. El salto permisivo NO_REGISTRO_PRODUCCION del almacenamiento no se porta a SCRUM-500: D-14 exige documento e inventario existentes.

El nodo XML usa como Id el ID de registro_producion_documental, no IdAlmacen ni el ID de la fila del índice. Tipologia_Documental recibe la descripción resuelta; el writer agrega un nuevo nodo, no localiza ni modifica uno ya existente.

## Hallazgos de recuperación y propagación

### H-01 — Fallo XML convertido en éxito principal

TryUpdateExpedienteIndiceXmlAsync captura cualquier excepción del servicio y devuelve Updated=false/POST_COMMIT_INCONSISTENCY. No relanza la causa ni activa por ese solo fallo el catch de compensación física/DB. La fase física devuelve Completed y conserva una advertencia interna. La prueba ExecuteAsync_ShouldKeepCompleted_WhenExpedienteIndiceXmlFailsPostCommit exige precisamente Completed y que el compensador no se ejecute; pasó en la ejecución focal.

DocumentStorageOrchestrator solo contrasta Completed/IdAlmacen y no copia ExpedienteIndiceXmlResult ni InconsistenciaPostCommit a AlmacenarDocumentoResult. El caso de uso construye success=true/message=OK, y el Controller devuelve Ok. La inconsistencia no llega al DTO público revisado. Es un comportamiento documentado de SCRUM-185; no demuestra recuperación SQL/XML completa ni satisface por sí solo el contrato nuevo.

### H-02 — Compensación SQL posterior al commit y por pasos

Cuando otra operación física sí lanza StoragePhysicalException, el ejecutor intenta compensar artefactos y el orquestador ejecuta StorageDbCompensationService. Este resta uso de disco/folios, marca inventario con ESTADO_ELIMINA_ERROR_ALMACENAMIENTO=1 y elimina índice SQL, log Workflow y fila del gabinete según el plan. Cada paso abre su propia transacción; puede producir OK, PARTIAL o FAILED, y la auditoría es un intento separado.

RevertExpedienteFoliosAsync resta NUMERO_ELECTRONICO_CONTENIDO mediante el repositorio legacy. No se observó en esas clases la restauración de ORDEN_INDICE, ULTIMA_PAGINA_INDICE ni NUMERO_FOLIOS_CONTENIDOS que actualizó el índice SQL. No es una transacción única que deshaga toda la incorporación. Estos planes de anulación/eliminación no corresponden a un cambio de tipología de un documento existente.

### H-03 — El compensador físico elimina el XML completo

Tras un resultado XML Updated=true, la ruta compartida del expediente se agrega a XmlIndiceExpedienteFinales. StorageCompensationManager procesa esa lista con File.Delete; no restaura el XML anterior ni retira solo el nodo incorporado. Si se invoca la compensación con esa entrada, puede borrar el índice de todo el expediente. Es un efecto identificado en el código; no se ejecutó ese borrado ni se afirma que ocurra en todo fallo XML. El fallo capturado en H-01 no activa por sí solo esta compensación.

### H-04 — Respaldo y bloqueo no constituyen recuperación durable

El writer utiliza .tmp y .bak fijos, File.Replace y elimina .bak antes de devolver Updated=true. No registra una operación recuperable ni conserva respaldo hasta coordinar el resultado global. Los semáforos solo cubren escritores que participan en el mismo proceso/diccionario. No se identificó en el recorrido revisado un reconciliador del XML índice tras caída o POST_COMMIT_INCONSISTENCY.

Existe admisión/reconciliación durable para procesamiento documental. StorageProcessingAdmissionService verifica un manifiesto de archivos y el XML propio del documento dentro de su directorio. El snapshot revisado no incluye la ruta/nodo del índice del expediente ni recupera su tipología; no se atribuye esa capacidad al reconciliador OCR/Office.

### H-05 — SQL y XML se construyen con cálculos diferentes

IndiceElectronicoBuilder usa el cálculo SQL de orden/páginas y una huella compuesta por metadatos. ExpedienteIndiceXmlBuilder fija página inicial 1, final al número de páginas, orden 0 (el writer calcula máximo XML+1) y huella SHA256 del ID de inventario. No se transmite el mismo cálculo del índice SQL al builder XML. La descripción de tipología sí usa en ambos casos ResolvedDescriptors.TipoDocumento con fallbacks equivalentes.

Por ello, un cambio de tipología no debe reconstruir el nodo con esos builders de incorporación ni recalcular folios, orden, fechas o huellas. Debe conservar los campos ajenos y modificar solo Tipologia_Documental del nodo inequívoco ya existente. La revisión no cambia la semántica histórica de las huellas ni afirma que sean firmas del contenido binario.

### H-06 — Ruta con fallback no inequívoco

ExpedienteIndiceXmlRepository consulta ra_ruta_expediente por disco y, si no hay resultado o falla, repite sin ese filtro con Limit=1. Construye la ruta con el expediente rellenado a nueve posiciones. Es reutilizable la convención de ruta, pero la nueva escritura debe acreditar una ruta única, distinguir fallo/ausencia y no tomar arbitrariamente una fila. No se comprobó en esta revisión qué expediente real sería afectado por una configuración ambigua.

## Aplicación al refinamiento de SCRUM-500

Reutilizar las capacidades comprobadas de conexión/transacción, lectura bloqueada del expediente, descripción de tipología, estructura/identidad del nodo y convención de ruta cuando esté acreditada. Crear el recorrido de modificación del nodo existente, conservando sus campos ajenos. No incrementar folios/orden ni invocar compensadores que anulen/eliminarían el documento o el XML compartido.

Para XML, comprobar la aplicabilidad real del expediente; su mera asociación no implica escribir un archivo. D-15 permite ausencia legítima de expediente y D-14 mantiene documento/inventario obligatorios. No usar el éxito tolerante del almacenamiento como evidencia de consistencia de la API nueva. R.7/P-06 permanecen abiertas hasta cerrar el protocolo de recuperación y sus pruebas; no se propone otra tabla automáticamente por esta revisión.

## Verificación y límites

Se ejecutaron 10 pruebas existentes de StoragePhysicalPhaseExecutorTests, ExpedienteIndiceXmlWriterTests, ExpedienteIndiceXmlServiceTests y ExpedienteIndiceXmlBuilderTests: 10 pasaron, 0 fallaron, 0 omitidas. El proyecto de pruebas se compiló con BuildProjectReferences=false usando dependencias locales ya compiladas; sus hashes se registran. Las pruebas observan mocks y archivos temporales propios. No prueban una transacción MySQL real, respuesta HTTP de extremo a extremo, apagado del proceso, escritores multiproceso ni recuperación durable. Tampoco cubren como prueba ejecutada H-03, H-05 o H-06; estos se sustentan en inspección de fuentes.
