# Avance de implementación — SCRUM-500

Estado vigente: 49/52 tareas completas. La matriz E2E real acordada queda trazada por variante en [38](38-Cobertura-E2E-Real-Acordada.md). El [caso Workflow entre series/subseries](37-Caso-Real-Workflow-Cambio-Serie-15398.md) cambió CONTABIL/15398 de 200 a 44 y de clasificación 13/18 a 5/9, con HTTP 200 y preservación de los otros siete documentos SQL/XML; el [negativo RA de Carolina](36-Preparacion-E2E-Radicacion-Sin-Permiso-Carolina.md) respondió 403 con WF presente y RA ausente. Hosts detenidos. Restan integración de commits finales, publicación y entrega (7.13, 8.10, 8.11); revisión arquitectónica global pendiente. Las anotaciones históricas siguientes no sustituyen este estado ni acreditan variantes reales no ejecutadas.


Continuación documental del flujo: inventario Roslyn de 1.257 símbolos/60 archivos, cinco diagramas y seis casos con revisión HTTP en 27/28. Se actualizan las referencias de estado de 01/05/06 y se conserva la historia de evidencias. La extracción inicial no es un PASS; el resultado independiente, sus huellas y el checkpoint de tareas se consultan en [29](29-Validacion-Documental-Local.md) y evidencias 255..257. No se modifica código productivo, almacenamiento ni datos reales.

Resultado real adicional: [Contabil/19263 con expediente 575](16-Caso-Real-RA-19263-Con-Expediente.md) pasa técnicamente con HTTP 200. Cuenta De Cobro 45 persiste en documento/inventario/índice/XML; se comparan los 700 nodos documentales y solo cambia la tipología del nodo 26393. Auditorías 12710/57369. Se conservan 41/52 tareas: no-op, retirada, negativos y Workflow reales siguen pendientes. Fuentes productivas sin cambios respecto de 151.

Estado: implementación en curso del flujo oficial, **41/52 tareas completas**. Controller PATCH, servicio de aplicación, AutoMapper, DI y worker propios están integrados y comprobados por HTTP en hosts aislados en modo Production. Almacenamiento permanece intacto. Las once tareas restantes conservan sus gates de configuración, documentación, recuperación, revisiones y entrega.

## Corrección vigente 140: E2E reales bajo supervisión

Resultado real posterior: [15](15-Caso-Real-RA-16281.md) registra el caso elegido por el usuario, Contabil/16281, radicado 2600496700166, destino Factura. Tras confirmar el usuario el permiso, el login real emitió Gestión 141/radicador 27/DA con capacidad RA. [157](Evidencias/157-e2e-real-ra-16281-resultado.json) acredita **200 OK**, cambio **46 → 44** en documento/inventario 23411 y clasificación 49/5/9 conservada; [158](Evidencias/158-e2e-real-ra-16281-verificacion-independiente.json) confirma ambas auditorías de la misma operación, log correlacionado, 12 campos conservados y almacenamiento intacto. El caso positivo real tiene PASS técnico. No se ejecutó otro PATCH ni se completan por ello los restantes casos de 6.15 o Workflow 6.14. Se conserva 41/52. El host temporal se detuvo; Factura permanece guardada.

La preparación [151](Evidencias/151-checkpoint-preflight-caso-real-ra.json) registra dos correcciones del recorrido propio y [150](Evidencias/150-resultados-http/), **337/337 correctas**, con las mismas 60 fuentes usadas en el caso real. No se alteraron permisos, catálogo ni almacenamiento desde el agente. El inventario LEG 139 corresponde a fuentes anteriores y debe regenerarse; no representa revisión vigente de las siete fuentes corregidas.

La evidencia [140-rectificacion-e2e-supervisados.json](Evidencias/140-rectificacion-e2e-supervisados.json) rectifica la aceptación E2E del checkpoint 136. Por instrucción explícita del usuario, 6.14/6.15 requieren entorno y datos reales acordados, ejecución con su supervisión y resultados observados. Están pendientes. El plan está en [14](14-E2E-Real-Supervisado.md).

[136-checkpoint-http-e2e.json](Evidencias/136-checkpoint-http-e2e.json) vincula **60 fuentes productivas** con [133](Evidencias/133-resultados-http/): **337 correctas, cero fallos y cero omitidas**, incluidas **24 integraciones MySQL aisladas**. Además, el runner entregable pasa **2/2 integraciones con fixtures** en [134](Evidencias/134-resultados-http/) y la regresión compatible pasa **97/97** en [135](Evidencias/135-resultados-http/). Las 20 fuentes de almacenamiento cotejadas conservan sus hashes; también se comprueba su copia en el worktree de la API cuando corresponde.

Se completan **4.43, 4.60, 4.61, 6.10, 6.11, 6.12 y 6.16**; se reabren 6.14/6.15. Las negativas de autorización/contexto y los lectores/escritores SQL ya implementados se aceptan con esta ejecución conjunta. La aceptación de las ventanas restantes de 6.13 se mantiene separada de las once ventanas de reinicio ya verificadas. Detalles de clases, firmas, DI, respuesta serializada y E2E en [13](13-Integracion-HTTP-Y-E2E.md).

La API se trabaja en el checkout aislado creado por funciones nativas OPSXJ, preservando las dos configuraciones locales previas de su checkout principal. 128 detectó dependencia del orden de registro de autorización; 129 la corrigió y 130 pasó los 42 contratos. 131 pasó los 44 casos HTTP e integración con fixtures iniciales; 132 agrega y comprueba una causa MySQL 1054 real que atraviesa un resultado fallido del motor hasta HTTP. 133 ejecuta la versión final completa.

El inventario estructural [139](Evidencias/139-inventario-leg-repos-completos.json) contiene **228 miembros afectados**, pero **no constituye aceptación semántica**: faltan las justificaciones por miembro de nombres impuestos y la revisión del aviso del detector v1 sobre IAsyncEnumerable. 138 conserva el intento limitado por la propiedad del worktree en el sandbox; 139 consulta todos los repositorios con la identidad propietaria. No se modifican safe.directory, el analizador ni los gates para resolverlo. ERR/LEG/DOC, reconstrucción y commits revisados siguen pendientes antes de publicar.

## Checkpoint previo 123

[123-checkpoint-recuperacion-reinicio.json](Evidencias/123-checkpoint-recuperacion-reinicio.json) vincula **52 fuentes productivas** con [122](Evidencias/122-resultados-fundamentos/): **293 correctas, cero fallos y cero omitidas**, incluidas **22 pruebas de integración MySQL**. Las 20 fuentes de almacenamiento de 24 conservan sus hashes.

La consulta nativa [124](Evidencias/124-estado-nativo-recuperacion-reinicio.json) informa 18 tareas pendientes y `nextAction=Completar tasks.md.`, conservando el hash del estado de orquestación. OpenSpec valida el cambio y confirma 34/52 completas; los gates de aceptación/publicación permanecen pendientes.

Se completó **4.53**: UbicacionesRecuperacionTipologiaRepository, ExploradorManifiestosTipologia, RecuperadorActualizacionTipologia y ServicioInicioRecuperacionTipologia. La unidad SQL acredita nuevamente los recursos y el contenido completo de la auditoría; el contenido privado no se serializa. El coordinador incorpora el hook previo a una nueva operación. Rutas y plan de un journal no proporcionan autoridad por sí solos.

Un hecho de integración ejecuta **once escenarios** con escritor/lector separados y MySQL real desechable: preparación, copia ausente, reemplazo parcial, referencia parcialmente publicada, commit confirmado, XML original por completar, cierre parcial, tercer hash, payload contradictorio, respaldo corrupto y transacción aún activa. El lector se inicia después de terminar el escritor salvo el caso deliberadamente activo, que debe permanecer pendiente; después otro lector recupera. Los casos resueltos preservan otros documentos y comprueban originales o destino sin nuevas auditorías.

Tres casos unitarios comprueban ausencia legítima de expediente sin journals, rechazo de una ubicación no acreditada y arranque/parada del servicio propio en un ámbito DI. La sonda, cuando se ejecuta fuera del arnés, comprueba un barrido sin aliases. 118 conservó el error de tipo RawConditions detectado al compilar; se corrigió la consulta nueva. 119 pasó siete ventanas iniciales; 120 pasó las once ventanas y los tres casos; 121 pasó 293 pruebas antes del ajuste final de conservación de causas de cierre. 122 compila y ejecuta la versión vigente.

**El registro final del servicio de arranque, Controller y mappings sigue en 4.60/4.61.** HTTP Production/E2E, la aceptación completa de 6.13 y ERR/LEG/DOC conservan tareas pendientes. No se certifican pérdida de energía, red/Unix, MySQL 5.1, dos servidores ni exclusión global del legado. Detalle técnico en [07](07-Recuperacion-Propia-Tipologia.md).

## Checkpoint previo 115

[115-checkpoint-coordinacion-sql-xml.json](Evidencias/115-checkpoint-coordinacion-sql-xml.json) vincula **47 fuentes productivas** con [114](Evidencias/114-resultados-fundamentos/): **288 correctas, cero fallos y cero omitidas**, incluidas **21 integraciones MySQL aisladas**. Las 20 fuentes de almacenamiento de 24 conservan sus hashes.

La consulta nativa [116](Evidencias/116-estado-nativo-coordinacion-sql-xml.json) confirma 19 tareas pendientes y `nextAction=Completar tasks.md.`, conservando el hash del estado de orquestación. OpenSpec valida el cambio y confirma 33/52 completas. Los gates de aceptación/publicación siguen pendientes.

Se completó **4.52** con `PreparadorTransaccionalTipologia`, `UnidadSqlActualizacionTipologia` y `CoordinadorActualizacionTipologia`, sus interfaces y modelos internos. Se liberan las transacciones preliminares antes de adquirir archivos y se revalidan todos los controles bajo los bloqueos definitivos. El commit ocurre después de los XML y se comprueba desde una conexión nueva, conservando bloqueos SQL durante la resolución de archivos. Código/firma y límites en [07](07-Recuperacion-Propia-Tipologia.md).

Los 17 casos de coordinación cubren orden, no-op, falta legítima de expediente, revalidación, cancelación, commit incierto y causas secundarias. Los cinco casos físicos cubren reemplazos, restauración parcial, conservación de otros documentos, otro documento del mismo XML tras cierre, terceros hashes y material manipulado. La integración RA real retira sin expediente y repite sin auditoría adicional. La integración WF real falla en el segundo XML, revierte SQL, restaura bytes originales y prueba MySQL 1205 al intentar modificar el documento durante la restauración. Reintentar aplica área/serie distintas (4/9, tipología 46); repetir queda en no-op con una auditoría por tabla.

109 conserva el fallo de permisos al sustituir XML con ACL heredadas mediante File.Replace; la sustitución propia pasó a File.Move con candidato protegido y 110 pasó sus cinco casos. 111 pasó las dos integraciones; 112 pasó 288 casos antes de la comprobación adicional de referencias en memoria; 113 pasó cinco casos con ella. 114 compila y comprueba la versión final con candidatos vinculados a operación. Estas comprobaciones no modifican almacenamiento.

**4.53 sigue pendiente**: recuperación/barrido desde un proceso nuevo tras efectos SQL/XML. Los commits inciertos se prueban con inyección mediante interfaces; no se declara probada una caída de proceso después de mutaciones SQL. Controller/DI/mapping, HTTP Production/E2E y aceptación final ERR/LEG/DOC conservan sus tareas. Las conexiones de integración usan un MySQL 8.0.36 desechable; no certifican dos servidores ni MySQL 5.1.

## Checkpoint previo 104

[104-checkpoint-preparacion-durable.json](Evidencias/104-checkpoint-preparacion-durable.json) vincula **43 fuentes productivas** con [103](Evidencias/103-resultados-fundamentos/): **264 correctas, cero fallos y cero omitidas**, incluidas **19 integraciones MySQL aisladas** y **21 casos del registro durable**. Las 20 fuentes de almacenamiento de 24 conservan sus hashes.

La consulta nativa [105](Evidencias/105-estado-nativo-preparacion-durable.json) informa 20 tareas pendientes y `nextAction=Completar tasks.md.`; conserva el hash de `orchestration-state.json`. OpenSpec valida el cambio y confirma 32/52 completas. Se conservan los gates de revisión/publicación pendientes.

Se completaron **4.13 y 4.51**. El manifiesto interno conserva operación independiente de RequestId, identidad/auditoría, recursos y hashes. `IRegistroDurableXmlTipologia` y `ISesionRegistroDurableTipologia` permiten integrar el coordinador con interfaces propias, en el mismo archivo que sus implementaciones. Preparan respaldo exacto y temporal por operación, protegen los archivos y publican la referencia de auditoría en todas las copias antes de permitir un reemplazo posterior.

Las pruebas comprueban bytes originales conservados, retirada y asignación del texto, DACL y denegaciones explícitas, pendientes y JSON/rutas manipulados, publicación parcial, PK contradictoria, corrupción de respaldo/temporal, tercer hash y ausencia de una copia. La competencia usa handles reales entre procesos; se comprueba también liberar el primer bloqueo al fallar el segundo. Tras terminar al escritor sin Dispose, se inicia otro proceso que descubre y valida el material desde disco.

Las referencias de auditoría de estas pruebas físicas son sintéticas. El registro no ejecuta SQL, reemplazos ni commit/rollback. **4.52 y 4.53 siguen pendientes**, junto con lectura SQL posterior, barrido de inicio, reconciliación y limpieza acreditada. Las pruebas no certifican pérdida de energía, volumen de red, otro filesystem ni exclusión global de escritores legados. Detalle y firmas en [07](07-Recuperacion-Propia-Tipologia.md); ERR/LEG/DOC conservan su aceptación final pendiente.

Se conservan las iteraciones: 96 detectó una comparación de SDDL demasiado estricta ante marcas de autoinherencia; 97 pasó 18/19 y detectó la normalización de ACE que realiza Windows. Se verifican permisos efectivos, incluyendo denegaciones, al persistirlos. 98 pasó los 262 casos previos al refuerzo del lector iniciado después de la caída. 99 pasó 263 casos con el lector iniciado después de la caída. 100/101 detectaron el rechazo de una DACL explícita al comparar su representación binaria en el directorio; se unificó la comprobación efectiva para directorios y archivos. 102 comprueba los 21 casos durables corregidos y 103 ejecuta la batería vigente completa con esos binarios.

## Checkpoint previo 94

[94-checkpoint-autorizacion-wf-ra.json](Evidencias/94-checkpoint-autorizacion-wf-ra.json) vincula **40 fuentes productivas** con [93](Evidencias/93-resultados-fundamentos/): **243 correctas, cero fallos y cero omitidas**, incluidas **19 integraciones MySQL aisladas**. Las 20 fuentes de almacenamiento de 24 conservan sus hashes.

Las tareas **4.40 y 4.41** están implementadas en `AutorizacionActualizacionTipologiaService` y `ContextoActualizacionTipologiaRepository`, con modelos propios en `ContextoAutorizadoTipologia.cs`. La autorización usa `ICurrentUserService`: permiso exacto e identidades/aliases del principal; no requiere agregar propiedades ISesion ni permite usar otro módulo como fallback.

En WF acredita la relación Gestión/Workflow, grupo/ruta/actividad, tarea activa y propietario efectivo. Admite tarea seleccionada y sin seleccionar; rechaza propietario directo/de flujo contradictorios y acceso solo por grupo. Obtiene gabinete y trámite del DAT/configuración de la ruta, acredita la dirección y contrasta hints. En RA exige el radicador relacionado, valida los candidatos/configuración antes de filtrar la dirección y exige una sola identidad. Ambas variantes invocan el lector existente de documento/inventario con gabinete y radicado canónicos; un documento fuera de ese contexto devuelve 404, sin alterar el lector previo.

Hay **45 casos unitarios nuevos** y **dos integraciones nuevas**. Las integraciones comprueban el servicio y motor reales con dos conexiones/transacciones al mismo MySQL desechable. Un tercer participante recibe 1205 al intentar cambiar tarea, relación del actor o radicador mientras los bloqueos siguen activos. Se comprueban motores InnoDB, rechazo real de MyISAM, direcciones ambiguas/desconocidas y causa original 1054 cuando falta una columna. No se ejecutan bases ni cuentas de negocio ni se certifica una topología de dos servidores.

La ejecución 90 comprobó 41 unidades antes de los últimos controles de motor/estado. En 92 pasaron 241/243: dos aserciones esperaban RELATION-INCONSISTENT cuando el lector existente, correctamente acotado por ENLASE, devolvía DOCUMENT-NOT-FOUND. Se corrigieron únicamente esas expectativas. 93 ejecuta las 243 satisfactoriamente.

Estos componentes conservan bloqueos para el coordinador, pero su invocación desde la API final y la coordinación SQL/XML siguen pendientes. No sustituyen firmas, expedientes, regla/política o UNICO ni acreditan aún E2E HTTP. ERR/LEG/DOC conservan sus tareas de aceptación final.

## Checkpoint previo 88

[88-checkpoint-escritor-auditorias-y-permisos.json](Evidencias/88-checkpoint-escritor-auditorias-y-permisos.json) vincula **37 fuentes productivas**, pruebas y fixtures con [87](Evidencias/87-resultados-fundamentos/): **196 correctas, cero fallos y cero omitidas**, incluidas **17 integraciones MySQL aisladas**. No usa bases ni cuentas de negocio. Las 20 fuentes de almacenamiento de la evidencia 24 siguen con los mismos hashes. MySQL 8.0.36 en contenedor no certifica por sí solo MySQL 5.1.

| Tarea completada | Recorrido comprobado |
|---|---|
| 4.26 | `EscrituraActualizacionTipologiaRepository.AplicarCambiosTipologiaAsync` revalida documento/inventario e índices, verifica motor/tipos/nullabilidad/longitudes y escribe únicamente el delta permitido. Comprueba filas y valores guardados, inserta y relee `logdocuarchi` y `ra_log_inventario`, y devuelve PK + GUID sin decidir commit/rollback |
| 4.29 | Perfiles reales en MySQL → repositorios existentes → `InicioModuloGestorL.IniciaModuloGestorToken` → constructores → `TokenService.CrearToken/ValidarToken` → `CurrentUserService.HasPermission`. Se verifican default 0, permisos independientes, IDs GD/WF/RA diferentes y revocación al reemitir |

La selección positiva comprobada cambia la clasificación de gabinete/inventario y solo la tipología de los índices existentes. La retirada conserva por separado la clasificación previa de cada registro y no requiere expediente. El escritor rechaza conflictos de estado/conjunto de índices, falta de una fila única afectada, Data indeterminado y retirada incompatible con la nullabilidad física. Un caso real con sql_mode permisivo y charset incompatible demuestra que la auditoría convertida se rechaza; otro provoca fallo en la segunda auditoría y verifica rollback completo mediante lectura independiente.

`logdocuarchi.id_tran` conserva el ID del documento. No se usa su autoincremental no único como prueba de commit. `RUT_DOCU` queda null si el esquema lo admite, sin inventar una ruta física; el mecanismo común de almacenamiento permanece intacto. Las auditorías contienen datos anteriores/nuevos e identidad de operación, sin XML completo. El repositorio conserva los fallos del proveedor y deja la resolución de la transacción al coordinador; por sí solo no acredita una reversión ni la coordinación con archivos.

Se conservan las ejecuciones: 79 pasó cinco casos y falló al crear un trigger de prueba por falta de SUPER, antes de invocar el escritor; se sustituyó por una restricción sintética del contenedor. 80 pasó los ocho casos del escritor. 81 pasó las 195 pruebas anteriores a la comprobación adicional de auditorías. 87 ejecuta la versión vigente con 196 correctas.

La prueba de permisos ejecuta el inicio real del módulo y valida el JWT firmado con una clave ficticia del fixture. No ejecuta el endpoint Account ni autenticación con cuentas reales; configuración de módulos/diagramador/DA/ADM son colaboradores controlados. El recorrido HTTP final de actualización, manifiestos, recuperación tras caída y E2E WF/RA siguen pendientes. Esta evidencia no declara aceptación integral ERR/LEG/DOC ni publicación.

## Checkpoint previo 75

[75-checkpoint-implementacion.json](Evidencias/75-checkpoint-implementacion.json) vincula los hashes de los **35 archivos de producción afectados**, pruebas y fixtures con la ejecución [74](Evidencias/74-resultados-fundamentos/): **186 correctas, cero fallos y cero omitidas**. Incluye siete integraciones con DapperCrudEngine real sobre contenedores MySQL 8.0.36 desechables, sin bases ni credenciales de negocio. El fixture no certifica por sí solo el despliegue MySQL 5.1.

Además de los primeros componentes inventariados abajo, están comprobados:

| Tarea | Componente | Evidencia de comportamiento |
|---|---|---|
| 4.23 | RestriccionesFirmaTipologiaRepository | Firma digital/electrónica actual bloquea; una firma exclusivamente histórica no acredita firma actual. Referencias/versión indeterminadas rechazan. Revocación del certificado no equivale a retirada de firma |
| 4.24 | ExpedienteActualizacionTipologiaRepository | Une vínculo directo e índices, comprueba todos los estados y diferencia ausencia legítima de referencia rota. Ruta XML única solo cuando aplica; no crea expediente/índice/archivo |
| 4.25 | UnicidadActualizacionTipologiaRepository | Bloquea/revalida regla y excluye documento actual. Usa radicado, tipología, serie y subserie cuando corresponde. Dos participantes conservaron la transacción hasta escribir; lectura independiente confirmó una sola asignación |
| 4.27 | EvidenciaAuditoriaTipologiaRepository | Contrasta PK de ra_log_inventario, GUID, documento, inventario, gabinete, usuario y contexto. Diferencia ausencia/coincidencia/contradicción; corrupción o consulta fallida no equivalen a ausencia |
| 4.43 parcial | ErrorActualizacionTipologiaFactory | Catálogo HTTP propio, causa privada conservada, proyección controlada antes de truncar y logs correlacionados. Dos pruebas HTTP en memoria Production; servicio/Controller y aceptación integral pendientes |

Los lectores rechazan `Success=true` con `Data=null`. Solo una colección vacía acreditada permite interpretar ausencia. El lector de auditoría no prueba por sí solo rollback de una transacción activa: el recuperador debe resolver antes sus bloqueos y comprobar también SQL/XML.

Se conservan las ejecuciones previas: 66 terminó con un recurso Docker desaparecido antes del SQL; el caso repetido pasó en 68. 73 detectó dos aserciones demasiado estrictas sobre JsonException frente a su subtipo JsonReaderException; se corrigieron las pruebas y 74 ejecutó todo satisfactoriamente. Los arranques de contenedores y la sincronización del arnés concurrente tienen esperas acotadas.

Los tests HTTP comprueban la factoría en un host de pruebas, sin Controller final ni autenticación real. Las integraciones comprueban lectores y el patrón SQL de UNICO; no acreditan todavía el escritor productivo, manifiestos, apagado/reinicio, recuperación ni E2E WF/RA. El cotejo de las 20 fuentes de almacenamiento inventariadas en 24 consta en 75: permanecen intactas.

## Asignación de permisos al iniciar sesión: contexto corregido

El usuario aclaró que debe revisarse la asignación dentro de este repositorio y sus hermanos al iniciar sesión. La [revisión vigente](12-Asignacion-Permisos-Inicio-Sesion.md) y la [evidencia 77](Evidencias/77-contexto-asignacion-inicio-sesion.json) trazan InicioSesionL → InicioModuloGestorL → perfiles → PermissionClaimsOrchestrator → TokenService. Los flags nuevos ya están en los modelos y constructores JWT. El recorrido de propiedades ISesion* existe, pero no contiene todavía esos campos. 4.29 queda comprobada en el recorrido de módulo/JWT por 88; 4.28 conserva su pendiente de configuración sin depender de modificar Docuadministracion. La ausencia de propiedades nuevas en ISesion* no añade por sí sola una obligación para la API JWT, cuyo consumidor existente es ICurrentUserService. La exploración 11/76 se conserva como historial fuera de ese foco.

## Historial de primeros componentes (41/57)

| Tareas | Componente real | Comprobación |
|---|---|---|
| 4.10/4.11 | Petición y respuesta en MiApp.DTOs/DTOs/GestorDocumental/TipologiasDocumentales/Actualizacion | Selección presente/null/omisión; rechazo de duplicados, campos ajenos, tipos y referencias incompatibles; JSON de clasificación y retirada explícita |
| 4.12/4.30 | Flags en los tres perfiles, emisión en constructores/catálogos y metadatos WF/RA/PR; metadato existente de Migración corregido | Default denegado, concesión solo con 1, módulos independientes y Migración conservada. La aceptación de asignación administrativa y renovación sigue en 4.28/4.29 |
| 4.20 | DocumentoInventarioTipologiaRepository | Identificador canónico registrado en system1.NOMBRE, gabinete InnoDB con columnas/tipos verificables, documento y vínculo de inventario únicos y válidos. No crea filas. La ausencia de expediente no impide esta resolución |
| 4.21 | ReglaActualizacionTipologiaRepository | Regla única por trámite/dirección/ID público, PK interna conservada, catálogo por ID+serie y referencias de área/serie/subserie acreditadas. No filtra por clasificación previa ni por subserie del catálogo público |
| 4.22 | PoliticaRetiradaTipologiaRepository | Una fila 0/1 acreditada; ausencia, duplicidad, valor desconocido y fallo se distinguen de una política permisiva |
| 4.42 | PlanificadorMutacionTipologiaDocumental | Positivo WF/RA aplica clasificación de la regla. Retirada conserva separadamente valores previos de gabinete/inventario y quita solo ID/descripción. Variante interna de solo tipología preparada para consumidores futuros, sin exponer sus APIs |
| 4.50 | PreparadorXmlTipologiaDocumental | Modifica solo el texto de Tipologia_Documental de un DocumentoIndizado existente por ID de inventario. Ausente/duplicado/incoherente rechaza. Conserva otros documentos, campos, atributos y valores. No escribe archivos físicos |

El preparador XML conserva exactamente los bytes si no cambia el texto. Al cambiarlo, serializa el DOM existente en UTF-8; puede normalizar formato/codificación sin cambiar los datos ajenos a la tipología. Retirar deja vacío el campo existente, sin borrar el documento ni agregar otro.

## Evidencia previa y alcance de las pruebas

[57-integracion-fundamentos.json](Evidencias/57-integracion-fundamentos.json) vincula los hashes de los 27 archivos de producción afectados, pruebas y fixtures con la ejecución [56](Evidencias/56-resultados-fundamentos/): **131 correctas, cero fallos y cero omitidas**. Incluye dos integraciones con DapperCrudEngine real sobre contenedores MySQL 8.0.36 desechables, sin usar bases ni credenciales de negocio. Esa versión del fixture no certifica por sí sola el despliegue MySQL 5.1.

La primera integración pasó para regla/política (52). La batería ampliada (53) detectó un error del lector nuevo de metadatos: RawConditions requiere el prefijo AND en el motor existente. Se corrigieron únicamente esos dos fragmentos (55), conservando el motor compartido. La ejecución 56 verifica la corrección y los negativos reales de documento/inventario; los resultados anteriores se conservan como historial.

Los tests con XML se ejecutan en memoria y no llaman al writer de almacenamiento. La integración valida consultas, referencias y rollback de fixtures; no acredita aún mutación de tipología, manifiestos, apagado/reinicio, concurrencia, HTTP Production ni E2E de la API. Por eso 6.10..6.16 siguen pendientes según su alcance completo.

El cotejo de hashes de las fuentes de almacenamiento inspeccionadas en 24 se conserva en 57. No se modifican almacenamiento, compensadores, workers, interfaces ni su configuración. Las normas [LEG](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md) y [DOC](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) requieren su aceptación final vigente antes de publicar; estos resultados parciales no la sustituyen.
