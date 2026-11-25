# Recuperación propia de actualización de tipología — SCRUM-500

Actualización de aceptación 6.13: **69 pruebas correctas, cero fallos/omitidas**, incluyendo dos integraciones nuevas y trece escenarios de reinicio. [Matriz por ventana, fuentes, TRX y límites](25-Ventanas-Fallo-Reinicio-Y-Concurrencia.md). Se completa 6.13 con alcance aislado; las referencias inferiores a once escenarios y aceptación pendiente corresponden a checkpoints históricos anteriores. No acredita E2E real adicional, pérdida eléctrica ni exclusión global de escritores externos.


Estado: preparación durable, coordinación dentro de la petición y recuperación tras reinicio (4.53) implementadas; checkpoint 123 y ejecución 122. Once escenarios se comprueban con MySQL y procesos separados. El registro de arranque/DI en la API sigue en 4.61; aceptación HTTP/E2E y revisión integral permanecen pendientes. Almacenamiento, interfaces, configuración, compensadores y esquema se conservan intactos.

## Soporte elegido y alcance

Reutilizar DapperCrudEngine/QueryOptions sin cambiarlos. El escritor implementado en 4.26 usa GetAllBeginTransAsync, UpdateExactBeginTransV2Async e InsertLongBeginTransV2Async para conservar causa, filas y PK, con relectura de valores antes de devolver el control al coordinador. Véase evidencia 88; esto no implementa todavía el protocolo durable. Los metadatos observados acreditan ra_log_inventario InnoDB con PK id_tran int auto_increment y CAMPOS text; no es necesario crear otra tabla para este diseño.

La auditoría de cambio se inserta en la misma transacción que las mutaciones. Su fila incluirá el ID de operación generado en servidor y los valores anteriores/nuevos dentro del detalle de campos de esta operación, con una versión identificable del formato. Usar los campos existentes conforme a su significado: ID_USER, ID_REGISTRO_PRODUCCION, fecha/hora, módulo, operación y CAMPOS. Validar límites y no truncar silenciosamente. El XML completo no se guarda en CAMPOS.

Obtener su PK con el motor en la conexión/transacción recibidas y conservarla en el registro durable antes de cambiar XML. Esa PK más el ID de operación y la identidad documento/gabinete/inventario permiten reconocer la auditoría exacta tras un commit incierto. No usar la igualdad de la tipología como prueba de commit ni suponer que un autoincremental ausente basta sin resolver una transacción aún en curso. Los otros registros de auditoría exigidos se insertan en la misma transacción.

Para operaciones con XML, usar un directorio de recuperación propio bajo la ubicación de XML acreditada por servidor; rutas y nombres por ID de operación, nunca por texto libre del cliente. El registro durable, temporal y respaldo pertenecen a los componentes nuevos de Actualizacion. No usar .tmp/.bak fijos del writer de almacenamiento ni invocar su UpdateAsync/compensadores.

El respaldo XML es material operativo protegido con el mismo nivel de acceso del archivo original, no un log ni evidencia pública. No exponer su contenido/ruta en HTTP o logs. Rechazar antes de modificar datos si no hay permisos, espacio, capacidad de persistencia o recuperación acreditados. No usar una carpeta temporal efímera como soporte durable.

## Identidad de operación y exclusión propia

Generar un ID de operación independiente de RequestId: el primero identifica la mutación y su recuperación; el segundo correlaciona la petición. Guardar documento, gabinete, inventario, expedientes/rutas canónicas, PK de auditoría, estado de preparación, hashes y referencias relativas de respaldo/temporal en el manifiesto. No guardar cadenas de conexión ni secretos.

Las instancias de la API nueva usan un bloqueo de archivo propio por XML canónico (apertura exclusiva y orden determinista de rutas) y bloqueos SQL sobre las filas afectadas. El bloqueo de archivo termina al liberarse el handle, incluso por caída; el manifiesto queda pendiente. El bloqueo debe probarse sobre el filesystem real antes de habilitar el recorrido. Procesar pendientes del documento/expediente bajo esos mismos bloqueos antes de admitir una operación incompatible.

Un SemaphoreSlim local puede optimizar competencia del mismo proceso, pero no es el mecanismo de exclusión durable ni compartido. No se declara que almacenamiento u otro escritor participe en el bloqueo propio. La condición del ambiente está separada al final.

## Secuencia sin XML aplicable

1. Acreditar actor/contexto/documento; abrir transacción SQL.
2. Revalidar documento/inventario, relaciones, regla/política, firmas y expediente cuando exista. Determinar explícitamente que no aplica XML.
3. Si todos los efectos ya coinciden, no mutar y responder CambioAplicado=false después de las validaciones.
4. Actualizar gabinete/inventario y el índice SQL si corresponde, comprobar filas e insertar auditoría con ID de operación en la misma transacción.
5. Confirmar SQL. Si el resultado es incierto, resolver la transacción y leer la auditoría exacta antes de concluir/reintentar; no fingir rollback.

No se crea expediente, inventario, índice o XML por ausencia de una relación. No incrementar contadores ni cambiar nombre, folios, orden, fechas o huellas del documento.

## Secuencia con XML aplicable

1. Resolver el conjunto completo de expedientes/XML y adquirir la exclusión propia en orden determinista. Resolver pendientes previos. Abrir transacción SQL y revalidar todas las fuentes; si cambió el conjunto de asociaciones, liberar/replanificar o rechazar sin mutaciones.
2. Leer cada XML bajo el bloqueo y exigir exactamente un DocumentoIndizado por ID de inventario, con un campo Tipologia_Documental inequívoco. No crear nodos de documento ni reconstruir el índice.
3. Construir la sustitución exclusivamente de tipología. Preparar respaldo exacto y nuevo temporal por operación, junto al archivo en el mismo filesystem; verificar integridad y conservar todos los campos/documentos ajenos.
4. Aplicar SQL y auditoría sin commit; obtener PK de la auditoría de inventario. Escribir el manifiesto preparado con esa PK, IDs, hashes y rutas relativas, antes del primer reemplazo XML. Vaciar datos de archivos de forma durable y sustituir el manifiesto mediante temporal propio; si no se acredita preparación completa, rollback y no reemplazar.
5. Revalidar que cada XML coincide con el hash original preparado. Reemplazar los archivos manteniendo los respaldos. Registrar fases sin depender de que la última marca de fase haya sobrevivido: la recuperación compara hashes y consulta la auditoría.
6. Tras reemplazar y comprobar todos los XML, solicitar commit SQL. No borrar respaldos antes de acreditar el resultado. Si falla el reemplazo, resolver rollback antes de restaurar; si falla/desconoce el commit, entrar al recorrido de resultado incierto.
7. Con commit acreditado, comprobar filas y XML del destino. Marcar la operación finalizada de forma durable y aplicar limpieza únicamente de sus propios temporales/respaldos cuando se pueda acreditar. Fallo de limpieza no autoriza borrar el XML de expediente ni declarar una compensación destructiva.
8. Responder 200 solo con coherencia acreditada. Si falta acreditación o recuperación, responder TIPDOC-UPD-RECOVERY-PENDING con diagnóstico seguro; conservar material operativo y bloquear operaciones incompatibles del recorrido nuevo mientras se resuelve.

La igualdad del ID de tipología no acredita misma asignación si la clasificación o alguna representación requerida difiere. La preparación debe validar que existen fuentes para restaurar cada archivo antes de modificar el primero.

## Resolución tras caída o desconexión

Un componente de recuperación propio de Actualizacion procesa manifiestos pendientes al iniciar el módulo y antes de operaciones sobre sus recursos; cualquier barrido periódico será acotado y pertenecerá al módulo nuevo. No usar ni modificar los workers de almacenamiento/OCR/Office. Comprobar el permiso operativo del proceso y las identidades del manifiesto antes de abrir archivos o consultar el alias acreditado; no confiar en un manifiesto manipulado.

Primero adquirir exclusión propia y abrir una conexión nueva que espere/adquiera los bloqueos SQL del documento/inventario. Una transacción anterior aún activa no equivale a rollback: si no se puede resolver antes del timeout, conservar el pendiente. Con la transacción anterior ya resuelta, leer por PK la auditoría y comprobar también el ID de operación/identidad; no buscar solo el último cambio del documento.

| Evidencia | Acción |
|---|---|
| Auditoría exacta confirmada; XML en hash nuevo | Finalizar coherentemente y conservar/limpiar material propio conforme a política |
| Auditoría exacta confirmada; algún XML todavía en hash original | Completar solo los XML pendientes si la exclusión y hashes lo permiten |
| Auditoría ausente y transacción anterior acreditada como no confirmada; XML en hash nuevo | Restaurar los anteriores desde respaldos verificados, sin cambiar documentos ajenos |
| Auditoría ausente/no confirmada; XML original | Cerrar la preparación abortada y limpiar solo sus archivos propios |
| XML con hash distinto de original y nuevo, identidad contradictoria o registro operativo dañado | No reemplazar a ciegas ni borrar respaldos; pendiente de reconciliación controlada |
| Base inaccesible, bloqueo no adquirido o commit todavía indeterminado | Mantener pendiente; no inferir ausencia de auditoría ni permitir reintento incompatible |

No borrar todo el XML, anular inventario, eliminar gabinete/índice ni restar folios para deshacer una actualización de tipología. Separar causa principal, fallo secundario de rollback y fallo secundario de restauración según ERR-03. Esta secuencia no convierte SQL/filesystem en una transacción distribuida.

## Conflictos de archivo: obligación técnica, sin agregar documentos

La exclusión propia cubre instancias participantes del recorrido nuevo. El escritor actual de almacenamiento puede haber leído el XML antes y hacer File.Replace después, sin conocer este bloqueo; el legado también puede escribir. Un hash comprobado antes/después de nuestra escritura no impide por sí solo una sustitución posterior basada en una lectura anterior.

El usuario precisó que no hay que agregar ningún documento. Se retira la pregunta anterior como decisión funcional solicitada: el agente debe concretar/probar la actualización puntual y sus conflictos sin ampliar el alcance ni asumir exclusión global. Las pruebas con otro escritor son una comprobación técnica de conservación de cambios, no una función de incorporación en esta API ni una autorización para modificar almacenamiento. No rebajar el contrato a éxito inconsistente ni declarar P-06 cerrada por esta precisión.

## Verificación requerida

En entorno aislado: fallo antes de preparar; pérdida del proceso tras manifiesto; reemplazo parcial de varios XML; rollback fallido; commit confirmado con respuesta perdida; DB no disponible durante recuperación; auditoría ausente/contradictoria; respaldo corrupto; escritor propio competidor y escritor externo con lectura anterior; nodos ausentes/duplicados; conservación de otros documentos/campos; limpieza acotada y ausencia de mutaciones de almacenamiento. Verificar la recuperación con un proceso nuevo, no solamente con catch en memoria. El conjunto integral sigue pendiente; la ejecución 103 comprueba la preparación, protección, exclusión y lectura tras caída descritas abajo. Aún no acredita reemplazos, resolución SQL ni reconciliación de 4.52/4.53.

## Implementación del registro de preparación (4.13/4.51)

El soporte nuevo reside en `MiApp.Models/Models/GestorDocumental/TipologiasDocumentales/Actualizacion/ManifiestoRecuperacionTipologia.cs` y `MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/Actualizacion/{RegistroDurableXmlTipologia,ProteccionArchivosTipologia}.cs`. El plan de mutación existente conserva la clasificación anterior/destino; el manifiesto `TIPDOC-XML-1` conserva identidad de operación, alias documental interno, documento/gabinete/inventario, actor/contexto, expedientes/índices, rutas canónicas, hashes SHA256 y referencias relativas al material operativo. La referencia de auditoría sigue usando el modelo y lector exactos de 4.27. Ninguno de estos modelos forma parte del DTO HTTP.

Cada XML tiene un directorio propio `.tipdoc-actualizacion-{SHA256 de ruta canónica}` bajo su directorio padre y un `exclusion.lock` abierto con `FileShare.None`. Las rutas se ordenan antes de adquirir los handles, que se liberan por `Dispose` o al terminar el proceso. No hay semáforo como única exclusión, ni escrituras en el XML original durante esta fase. No se crea el archivo original cuando falta. Los enlaces/reparse points y rutas ajenas al conjunto acreditado se rechazan.

El directorio se crea protegido y los archivos operativos copian la DACL del XML antes de escribir contenido. En Windows se exige herencia protegida y se comprueban permisos: el sistema puede convertir ACE heredadas en explícitas y unir máscaras repetidas de la misma identidad. Esa normalización no autoriza a omitir denegaciones; las ACE no acreditables rechazan. La rama Unix limita directorio/archivos al propietario, pero las pruebas locales de esta entrega se ejecutan en Windows y no certifican otro filesystem.

| Símbolo propio | Contrato y efecto |
|---|---|
| `IRegistroDurableXmlTipologia` / `RegistroDurableXmlTipologia.AbrirRecursosXmlAsync(IReadOnlyList<ExpedienteActualizacionTipologia>, CancellationToken)` | Devuelve `Task<ISesionRegistroDurableTipologia>` con los bloqueos propios retenidos. La sesión implementa su interfaz en el mismo archivo. Solo debe invocarse si aplica XML; el recorrido legítimo sin expediente/XML será coordinado directamente en SQL por 4.52 |
| `SesionRegistroDurableTipologia.ConsultarOperacionesPendientes()` | Devuelve `IReadOnlyList<ManifiestoRecuperacionTipologia>`. Descubre copias concordantes desde cualquier recurso; corrupción, estado desconocido, campos JSON repetidos y recursos contradictorios producen pendiente, sin interpretar ausencia |
| `PrepararMaterialOperacion(IdentidadRecuperacionTipologia, string?, EstadoSqlRecuperacionTipologia? = null)` | Devuelve `ManifiestoRecuperacionTipologia` en `MaterialPreparado`. Primero valida todos los XML; después crea respaldo exacto y temporal nuevo por GUID, fuerza escritura y publica el manifiesto en cada recurso. El coordinador conserva también plan SQL y asociaciones. No cambia SQL/XML |
| `GuardarReferenciaAuditoria(Guid, ReferenciaAuditoriaTipologia)` | Devuelve el manifiesto en `AuditoriaIdentificada`, con PK e identidad concordantes en todas las copias. No prueba commit. No permite cambiar la PK por otra después de publicarla |
| `AcreditarPreparacionParaReemplazo(Guid)` | Devuelve el manifiesto solo si todas las copias tienen la misma auditoría y los originales/respaldos/temporales conservan sus hashes. Un tercer hash conserva el pendiente y nunca provoca restauración ciega |
| `Dispose()` | Libera exclusivamente handles propios y conserva material operativo. Nombre impuesto por `System.IDisposable`; excepción LEG-07 documentada |

La preparación inicial ya queda registrada antes de que el coordinador solicite escritura SQL. Tras recibir la referencia de auditoría sin commit, la publica en cada copia mediante temporal nuevo, `Flush(true)` y `File.Replace`. Una caída puede dejar una copia en `MaterialPreparado` y otra en `AuditoriaIdentificada`: la consulta conserva la única referencia concordante para la recuperación futura, pero **no autoriza reemplazo** hasta comprobar todas las copias. Identidades o PK contradictorias bloquean. No se deduce commit por la fase ni por la tipología.

Las escrituras usan `CreateNew`, `WriteThrough`, vaciado físico de los archivos y lectura posterior. Esto debe distinguirse de una certificación de pérdida de energía del dispositivo o de un volumen de red: la prueba de proceso terminado no certifica esos escenarios. Los fallos se transportan mediante `FalloActualizacionTipologiaException` conservando causa privada, con `TIPDOC-UPD-RECOVERY-PENDING`, etapa `recovery` y operación controlada `PrepararRecuperacionTipologia`; no se exponen rutas, contenido ni mensajes crudos del filesystem.

La entrega inicial 104 prepara y descubre pendientes. El coordinador de reemplazos/transacciones (4.52) se describe en la ampliación siguiente; la reconciliación desde un proceso nuevo (4.53) y el barrido de inicio conservan su tarea pendiente. La exclusión propia no obliga a participar a almacenamiento ni a escritores externos y la comprobación de hashes no es un CAS global.

## Coordinación SQL/XML dentro de la petición (4.52)

Las implementaciones nuevas están en `MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/Actualizacion/{PreparadorTransaccionalTipologia,UnidadSqlActualizacionTipologia,CoordinadorActualizacionTipologia}.cs`, con sus interfaces en los mismos archivos. Los modelos propios `PreparacionTransaccionalTipologia`, `EstadoSqlRecuperacionTipologia`, `EstadoConfirmacionSqlTipologia` y `ResultadoCoordinacionTipologia` están en `MiApp.Models/Models/GestorDocumental/TipologiasDocumentales/Actualizacion/CoordinacionTransaccionalTipologia.cs`.

| Símbolo real | Firma y responsabilidad |
|---|---|
| `IPreparadorTransaccionalTipologia.AcreditarPlanTransaccionalAsync` | `(ActualizarTipologiaWorkflowRadicacionRequestDto, long, Guid, IDbConnection, IDbTransaction, IDbConnection?, IDbTransaction?, CancellationToken) -> Task<PreparacionTransaccionalTipologia>`. Autoriza y acredita firmas, expedientes, regla/política y UNICO con los componentes existentes |
| `IUnidadSqlActualizacionTipologia.AbrirTrabajoSqlAsync` | `(ActualizarTipologiaWorkflowRadicacionRequestDto, long, Guid, CancellationToken) -> Task<ITrabajoSqlActualizacionTipologia>`. Obtiene aliases del principal y abre conexiones/transacciones distintas; conserva los bloqueos hasta la resolución |
| `IUnidadSqlActualizacionTipologia.AcreditarResultadoSqlAsync` | `(PreparacionTransaccionalTipologia, ReferenciaAuditoriaTipologia?, CancellationToken) -> Task<IResultadoSqlActualizacionTipologia>`. Abre conexión/transacción nueva, espera bloqueos de documento/inventario y contrasta clasificación completa, asociaciones, índices y auditoría exacta; conserva los bloqueos mientras el coordinador actúa sobre XML |
| `ICoordinadorActualizacionTipologia.CoordinarActualizacionTipologiaAsync` | `(ActualizarTipologiaWorkflowRadicacionRequestDto, long, CancellationToken) -> Task<ResultadoCoordinacionTipologia>`. Coordina lectura preliminar, exclusión propia, revalidación, escritura/auditoría, archivos, commit y comprobación posterior |
| `ISesionRegistroDurableTipologia.AplicarReemplazosPreparados` | `(Guid) -> void`. Exige auditoría replicada y material íntegro; sustituye originales esperados, conserva respaldos y comprueba los hashes nuevos |
| `ISesionRegistroDurableTipologia.ReconciliarRepresentacionesXml` | `(Guid, EstadoConfirmacionSqlTipologia) -> void`. Solo tras evidencia SQL acreditada completa nuevos o restaura originales; un tercer hash conserva el pendiente |
| `ISesionRegistroDurableTipologia.FinalizarOperacionXml` | `(Guid, EstadoConfirmacionSqlTipologia) -> bool`. Verifica todos los hashes finales, publica certificados terminales y limpia únicamente respaldo/temporal propios con hash válido. False conserva material propio por limpiar |

La primera lectura completa identifica las asociaciones; se revierte y cierra antes de adquirir archivos. Después se reabre SQL y se vuelven a acreditar los controles completos bajo la exclusión de archivos. Cambios de actor/contexto/documento/inventario o asociaciones rechazan sin mutar. La ausencia legítima de expediente no invoca el registro XML y sigue el recorrido SQL. El no-op pasa también por todos los controles, no solicita commit ni genera auditoría ficticia.

El manifiesto conserva ahora el plan anterior/destino, radicado canónico, asociaciones e identificación del texto XML de destino. Durante la petición, la sesión conserva una representación lógica inmutable de la preparación y de la auditoría recibidas del servidor. Las copias leídas deben mantener esas referencias; editar plan, hashes, descripción o PK no autoriza otra escritura. Tras reinicio, 4.53 deberá acreditar nuevamente esas fuentes contra SQL: la memoria de la petición anterior no constituye una solución durable por sí sola.

El escritor se ejecuta sin commit. Su referencia se persiste antes del primer reemplazo. Cada candidato XML deriva su nombre del material de la operación más un nonce y se prepara protegido en el mismo filesystem. La sustitución propia usa `File.Move(..., overwrite: true)`, conservando la DACL acreditada del candidato; el ensayo 109 detectó pérdida de acceso con la combinación de ACL heredadas y `File.Replace` sobre el XML. La publicación del manifiesto protegido continúa usando `File.Replace`. Este cambio se limita al componente nuevo; almacenamiento permanece intacto.

Tras reemplazar se solicita commit documental y se cierran los handles anteriores. Una conexión nueva mantiene bloqueos de documento/inventario durante la comprobación y la resolución de archivos. Auditoría exacta y estado SQL de destino permiten finalizar; auditoría ausente con transacción anterior resuelta y estado previo comprobado permiten restaurar. Estado contradictorio, base inaccesible, rollback sin acreditación o tercer hash conservan pendientes. La cancelación HTTP no cancela esa resolución iniciada. Las excepciones de rollback/cierre/restauración se conservan separadas de la causa principal; los diagnósticos privados están excluidos de serialización mediante `JsonIgnore`.

Antes de limpiar se publica la fase terminal en todas las copias; los JSON activos pasan a certificados privados `.finalizada`. Una caída durante publicación/cierre conserva registros pendientes para 4.53. Los certificados terminados no se interpretan como operaciones activas de otro documento que comparte XML. Se eliminan únicamente el respaldo y temporal conocidos si su hash sigue siendo el registrado; no se elimina el XML del expediente. El barrido de certificados antiguos y huérfanos no se implementa aquí.

El alcance de 4.52 corresponde a resolución dentro de la petición. La ampliación siguiente implementa 4.53; las verificaciones HTTP/E2E y la aceptación completa de 6.13 conservan sus tareas.

## Recuperación en un proceso nuevo (4.53)

`UbicacionesRecuperacionTipologiaRepository` lee aliases de la fábrica configurada y las rutas existentes de `ra_ruta_expediente`, exige InnoDB y configuración inequívoca, y deriva las carpetas canónicas por disco. Un alias sin tabla documental devuelve colección vacía; un fallo o datos indeterminados no se interpretan como ausencia. No crea rutas, tablas ni configuración de almacenamiento.

`ExploradorManifiestosTipologia` enumera incrementalmente solo los JSON activos de directorios propios bajo esas ubicaciones, sin seguir enlaces. Lee JSON acotado y rechaza nombres/propiedades ambiguos. Un candidato no autoriza a abrir sus rutas: `UnidadSqlActualizacionTipologia.ResolverRecursosRecuperacionAsync(string, ManifiestoRecuperacionTipologia, CancellationToken)` obtiene primero los recursos reales del documento/inventario registrado y libera esa lectura antes de esperar archivos. El recuperador comprueba que la ubicación física del candidato pertenece a ese conjunto canónico.

Después adquiere los bloqueos de archivo del conjunto real, relee los journals y abre otra transacción SQL. `AcreditarRecuperacionSqlAsync(string, ManifiestoRecuperacionTipologia, CancellationToken)` espera los bloqueos del documento/inventario y compara filas, asociaciones e índices con anteriores/destino. Si hay auditoría confirmada, también contrasta su contenido completo: modo/regla, valores anteriores/nuevos de gabinete/inventario, todos los índices anteriores y aplicabilidad del cambio XML. El plan acredita si NOMBREAREA existe físicamente en el gabinete; cuando falta, su proyección es null y no se espera ni se escribe esa columna. La relectura comprueba de nuevo la aplicabilidad contra metadatos, sin aceptar una indicación arbitraria del journal. Un encabezado coincidente con payload contradictorio conserva pendiente. El contenido SQL solo se mantiene en memoria con `JsonIgnore`.

`RecuperadorActualizacionTipologia` conserva esos bloqueos mientras completa o restaura los archivos conocidos y finaliza sus certificados. Un journal sin referencia de auditoría solo puede cerrar una preparación con XML originales; no autoriza restaurar un supuesto reemplazo que el protocolo no pudo iniciar. Se recuperan copias de preparación o referencias publicadas parcialmente y cierres con alguna copia `.finalizada`; contradicciones, tercer hash, respaldo corrupto o transacción anterior aún no resuelta conservan material y pendiente. La recuperación no actualiza SQL ni crea documentos/filas/nodos.

`RecuperarAntesDeOperacionAsync(PreparacionTransaccionalTipologia, CancellationToken)` selecciona el documento y sus XML compartidos, incluyendo el documento que actualmente no tenga expediente. Sin journals/configuración aplicable, esa ausencia legítima no bloquea. El coordinador tiene el hook previo a adquirir sus archivos definitivos. `RecuperarUbicacionesConfiguradasAsync(CancellationToken)` realiza el barrido completo con conteos y causas privadas por pendiente.

`ServicioInicioRecuperacionTipologia` es un `BackgroundService` propio: invoca el primer barrido al arrancar en un ámbito DI independiente, limita cada intento a dos minutos y programa pasadas periódicas. Sus logs contienen únicamente correlación, etapa, operación, duración y conteos/códigos controlados. `ExecuteAsync` conserva el nombre impuesto por `BackgroundService`, sujeto a la excepción LEG-07 por miembro. **El registro modular de 4.61 está implementado y comprobado** en el checkpoint [136](Evidencias/136-checkpoint-http-e2e.json): arranca en el host aislado de integración Kestrel en modo Production con fábrica de conexiones dirigida exclusivamente al fixture. Detalle de DI y pruebas en [13](13-Integracion-HTTP-Y-E2E.md).

La prueba con MySQL desechable inicia un escritor y lo termina sin Dispose en una ventana seleccionada. Solo después inicia otro proceso lector, con servicios y conexiones nuevas. Comprueba once escenarios: preparación sin auditoría; una copia aún no publicada; reemplazo parcial sin commit; publicación parcial de referencia; commit confirmado; un XML original por completar; cierre parcial; tercer hash; payload SQL contradictorio; respaldo corrupto; y escritor todavía vivo con transacción activa. En este último caso no se infiere rollback: se conserva pendiente y una lectura nueva, posterior a terminar el escritor, restaura los originales. Los escenarios sanos verifican los bytes originales o la tipología de destino y conservación de otros documentos, sin auditorías adicionales.

Las pruebas usan Windows local y MySQL 8.0.36, con conexiones/procesos distintos a una misma base desechable. No certifican pérdida de energía, volúmenes de red, Unix, MySQL 5.1, dos servidores ni exclusión global de escritores legados. La aceptación integral ERR/LEG/DOC y el resto de las ventanas de 6.13 continúan pendientes; HTTP aislado se comprueba posteriormente en 133/134; los E2E reales bajo supervisión siguen pendientes según 140.

Evidencia de preparación: [104-checkpoint-preparacion-durable.json](Evidencias/104-checkpoint-preparacion-durable.json) identifica fuentes y pruebas por SHA256; [103](Evidencias/103-resultados-fundamentos/) registra 264 casos correctos, incluidos 21 del registro y 19 integraciones MySQL de los componentes previos. El proceso escritor de la sonda termina sin Dispose; se inicia después un lector separado que adquiere los bloqueos y acredita material/auditoría sintética desde disco. Esto no confirma SQL ni ejecuta recuperación de un documento de negocio.
