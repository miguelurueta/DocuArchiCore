# SCRUM-485 — Auditoría de regresión de la ampliación

Fecha: 2026-11-01. Dictamen vigente: **REG-01..05 corregidos; verificación focal aprobada con 153/153 y MySQL local 11/11. E2E real ejecutada con 37 comprobaciones aprobadas y siete diferencias residuales; revisión integral pendiente.** La evidencia inicial y sus hallazgos se conservan abajo como antecedente; no representan el estado del borrador corregido. Complementa [10-Ampliacion-Correcciones-Alta-Radicacion.md](10-Ampliacion-Correcciones-Alta-Radicacion.md).

## Resultado del borrador corregido

Evidencia actual: [verificacion-ampliacion-focal-2026-11-01.json](Evidencias/verificacion-ampliacion-focal-2026-11-01.json), con comandos ejecutados, resultados por prueba y hashes de los 14 archivos preparados. Se reconstruyeron todas las fuentes de Repository y Services en proyectos aislados dentro del coordinador y se utilizó el runner oficial de pruebas, incluyendo HTTP real sobre Kestrel en Production con persistencia y autenticación dobladas explícitamente. No es la E2E contra los esquemas de negocio.

Las 153 pruebas focales pasan sin omisiones. Los 11 casos MySQL pasan contra la instancia local 5.1.37-community con tablas InnoDB en esquemas efímeros propios: alta/alta, alta/toma, toma/toma, contextos diferentes, rollback, auditoría y confirmación/reintento de vínculo. No se usó Docker ni se modificaron filas de negocio existentes. El fixture tiene un esquema focal y no sustituye la comparación de todas las tablas reales DA/WF.

REG-01 conserva la modalidad de respaldo antes de evaluar la política; REG-02 omite actualizar la tarea cuando no se suministra; REG-03 conserva el AppResponses fallido del método anterior y añade diagnóstico interno compatible. REG-04 mantiene constructores anteriores y suministra la fábrica DA a los consumidores de escritura; REG-05 incorpora las nuevas lecturas protegidas a los dobles de pruebas. Las expectativas del marcador general y destinatario externo se actualizaron con pruebas específicas de la matriz y separación de identidades.

El alta toma primero el bloqueo del consecutivo, conserva su aislamiento anterior y después bloquea la fila de plantilla y consulta el activo antes de incrementar. La toma bloquea plantilla/activo y actualiza bajo ReadCommitted. Este orden corrigió un deadlock 1213 reproducido en el primer ensayo MySQL entre plantillas distintas. Ambos ensayos se conservan en el trabajo local; la evidencia vigente corresponde a la ejecución final aprobada. Los escritores legacy intactos no toman esta exclusión; no se promete unicidad global frente a ellos.

La fecha de negocio y el vencimiento recibidos se conservan. Las columnas locales reciben el instante operativo local y los nombres explícitamente UTC reciben su conversión. El endpoint de vencimiento se verificó por HTTP para base dominical, feriado, base laboral, cambio de año y cero días.

Actualización 2026-11-02: la copia exacta se aplicó a los hermanos y la compilación completa terminó con cero errores. Se repitieron 153/153 focales y 11/11 MySQL contra sus binarios finales. La revisión LEG pasó para 57 miembros; el control DOC pasó sobre 370 símbolos, cuatro diagramas y seis casos. Evidencia vigente: [verificacion-fuentes-finales-2026-11-02.json](Evidencias/verificacion-fuentes-finales-2026-11-02.json). Los archivos y resultados anteriores se conservan como etapas históricas.

Estado posterior: E2E real y comparación de ocho grupos/171 columnas ejecutadas, con siete diferencias residuales documentadas en 13-E2E-Real-Comparacion-Legacy.md. Pendientes: perfiles restantes y aprobación integral. La consulta de precondiciones del 2026-11-01 no encontró activos para radicador 27/plantilla 67; eso no garantiza que continúen ausentes al ejecutar. Rectificación del diagnóstico: los indicadores observados en metadata no establecen una relación funcional de PLACA con interna/externa. El usuario aclaró que PLACA es independiente de esa distinción. Se retira el supuesto defecto de modalidad y el bloqueo deducido de él. La entrada posterior reutilizó TipoRadicado y PLACA de 0098, con diferencias declaradas frente a legacy; los campos dinámicos se validan por su configuración efectiva. Publicación y merge continúan detenidos.

## Antecedente: primer borrador rechazado

Los archivos preparados permanecen en `.tmp/scrum485-implementation/stage/`. La escritura solicitada a los repos hermanos se interrumpió y no llegó a ejecutarse. Antes y después de esta auditoría se verificaron los hashes del manifiesto: los 14 destinos siguen en su estado original, incluidos los tres archivos nuevos que no existen en los hermanos. No se modificaron tablas, configuración, API en ejecución ni código productivo de Services/Repository.

## Prueba diferencial ejecutada

Se compilaron dos versiones aisladas de Repository dentro de `.tmp`: una con las fuentes actuales y otra con las mismas fuentes más el overlay del borrador. Ambas compilaciones terminaron con código 0. Se ejecutaron, sin modificar sus aserciones, 14 métodos Fact existentes de:

- `tests/TramiteDiasVencimiento.Tests/RegistrarRadicacionEntranteRepositoryTransactionTests.cs`.
- `tests/TramiteDiasVencimiento.Tests/TomarRadicadoPendienteRepositoryTests.cs`.

Se añadió una comprobación temporal del contrato de módulo 3 que proporciona una fábrica/conexión ADO.NET de prueba a la versión nueva, deja vacía la consulta de otro activo y captura el UPDATE. Comprueba que tomar sin tarea no escribe `id_tarea_workflow`. Su fuente preservada está en [Modulo3PreservacionTests.cs.txt](Evidencias/auditoria-regresion/Modulo3PreservacionTests.cs.txt).

El ejecutor local invoca los métodos y sus aserciones Xunit. **No es una ejecución completa de `dotnet test` ni una prueba MySQL/HTTP/E2E.** No modifica las expectativas para conseguir un resultado favorable. Las primeras compilaciones del arnés necesitaron resolver referencias internas y de framework; los resultados de la tabla son las ejecuciones finales, después de corregir el arnés sin modificar las fuentes bajo revisión.

| Versión | Comprobaciones | Aprobadas | Fallidas |
|---|---:|---:|---:|
| Fuentes actuales | 15 | 15 | 0 |
| Borrador preparado | 15 | 8 | 7 |

Evidencia: [auditoria-regresion-borrador-2026-11-01.json](Evidencias/auditoria-regresion-borrador-2026-11-01.json). Incluye resultados, clasificación, hashes de ensamblados y fuentes de pruebas. La compilación de Repository no demuestra que el borrador de Services compile ni que la API sea compatible.

## Hallazgos comprobados y clasificación

Las rutas son relativas al repositorio indicado. Los hallazgos describen el borrador local, no defectos desplegados por esta ampliación.

| ID | Clasificación | Evidencia y efecto | Condición para continuar |
|---|---|---|---|
| REG-01 | Regresión comprobada, bloqueante | `MiApp.Repository/Repositorio/Radicador/Tramite/RegistrarRadicacionEntranteRepository.cs`: se mueve Evaluate antes de copiar tipoModuloRadicacion al request. Con modalidad backend ausente y argumento 2, el borrador puede evaluar el default 1 y omitir Q08. La prueba existente del fallback pasa en la base y falla en el borrador. | Canonicalizar la modalidad antes de evaluar la política y conservar los fallbacks existentes en control de activo, Q08 y marcador; probar modo backend configurado y ausente. |
| REG-02 | Regresión comprobada, bloqueante | `MiApp.Repository/Repositorio/Radicador/Tramite/TomarRadicadoPendienteRepository.cs`: el UPDATE nuevo escribe incondicionalmente id_tarea_workflow. Con módulo 3 y valor nulo borra el vínculo; el código actual omite ese campo. La comprobación adicional pasa en la base y falla capturando el SQL del borrador. | Conservar la omisión del vínculo cuando no se envía una tarea, además de las validaciones existentes para cero/negativo. La exclusión atómica no debe cambiar campos ajenos a la toma. |
| REG-03 | Regresión de contrato interno comprobada, bloqueante | El repositorio de alta deja de devolver AppResponses fallido ante un fallo de paso y lanza DatabaseOperationDiagnosticException. La prueba existente de Q04/rollback, que espera respuesta, pasa en la base y falla por excepción en el borrador. | Preservar el contrato de los consumidores o adaptar explícitamente todos con evidencia compatible. Reutilizar el patrón de diagnóstico interno/overloads existente para conservar causa sin cambiar silenciosamente el contrato anterior. |
| REG-04 | Dependencia/compatibilidad de construcción pendiente | TomarRadicadoPendienteRepository añade una fábrica opcional en firma, pero la vuelve obligatoria al ejecutar. La construcción anterior solo con engine compila y luego falla. Hay consumidores de prueba reales con esa construcción. | Inventariar y actualizar construcción/DI y consumidores directos; no presentar como compatible una dependencia opcional que falla en el recorrido antes válido. No habilitar un camino sin exclusión para hacer pasar pruebas. |
| REG-05 | Fixture pendiente, no demuestra por sí solo una regresión productiva | La prueba con módulo backend que exige Q08 no simula las nuevas lecturas de plantilla/activo; termina en excepción antes de validar Q08. | Ampliar el doble con las consultas nuevas y ejecutar integración real de la exclusión. No debilitar la protección para ajustarse al doble anterior. |
| REG-06 | Diferencia esperada por corrección | La prueba del registro general espera Flag_Flow 1 y el borrador devuelve 0. Esa es la corrección propuesta para el caso explorado. | Actualizar expectativas solo después de verificar matriz de modalidades y consumidores; añadir antes/vínculo/fallo, no sustituir todas las expectativas por la constante nueva. |
| REG-07 | Diferencia esperada por corrección | La prueba de respuesta espera el destinatario interno y el borrador entrega el remitente externo. Esa es la corrección explorada de DESTINATARIO. | Probar por separado remitente externo, responsable interno, propietario y el indicador requiere_respuesta; no clasificar esta diferencia buscada como regresión solo por fallar la expectativa antigua. |

## Riesgos pendientes por cada corrección

| Frente | Riesgo todavía no descartado | Verificación exigida en las tareas |
|---|---|---|
| Activo único | El lock de la fila de plantilla serializa también usuarios distintos de esa plantilla. La lectura usa InnoDB verificado, pero no se probó contención, deadlock ni alta/toma concurrentes. Puede haber activos históricos que el control nuevo ahora rechace. | Pruebas MySQL alta/alta, alta/toma, toma/toma, rollback y contextos diferentes; justificar orden y amplitud de locks. Diagnosticar activos previos sin repararlos automáticamente. |
| Consecutivo dinámico | Debe prepararse después de obtener el consecutivo; no cambiar tarea reutilizada ni introducir un hint del cliente como fuente. | Persistencia y consulta por RADICADO dinámico, conservación de configuración y regresión de reutilización. |
| Solicitud de respuesta | Corregir DESTINATARIO no autoriza sustituir responsable/IDs; el indicador debe proceder de requiere_respuesta. | Participantes distintos y casos requiere_respuesta 0/1 sobre columnas reales. |
| Marcadores | Extender los valores del caso módulo 2 a otros módulos, marcar 7 sin vínculo confirmado o rechazar vínculos previos por un marcador inesperado. | Matriz módulo/etapa/consumidor, éxito/fallo/reintento y transacción DA de vínculo; no alterar estado DA ni marcadores Workflow para superar validaciones. |
| Fechas | El borrador pasa fecha local a candidatos de columna que incluyen nombres explícitamente UTC. Unificar el instante no significa que todas las representaciones deban ser iguales. | Mapeo por columna/consumidor, representación local o UTC del mismo instante, medianoche y fechas documental/vencimiento conservadas. No normalizar una fecha histórica mediante un formateador que ignore su argumento. |
| Vencimiento | Cambia la regla del servicio compartido para bases no laborables; las expectativas anteriores no bastan para aprobar fines de semana/feriados ni otros consumidores. | Matriz de calendario y HTTP del endpoint existente. El POST no recalcula silenciosamente una fecha elegida por el usuario. |
| Auditoría | desc_op/CAMPOS deben corresponder al esquema real y al registro correcto; no filtrar esos campos a logs técnicos ni perder el rollback ante error. | Persistencia parametrizada, tipos/longitudes, contenido esperado, fallo Q07 y evidencia sanitizada. |
| Contratos/legibilidad | Añadir métodos descriptivos y parámetros opcionales no garantiza compatibilidad binaria ni conserva excepciones/DI. | Reconstrucción completa, consumidores y contratos comprobados, XML/nombres útiles con excepciones justificadas, HTTP Production y ERR-01..08 vigentes. |

## Reproducción local y límites

Preparación local: `node .tmp/scrum485-implementation/preparar-auditoria-regresion.cjs`.

Compilaciones ejecutadas: `dotnet build .tmp/scrum485-implementation/auditoria-regresion/baseline-repository/Repository.csproj -v quiet` y su equivalente `draft-repository`; después `dotnet build` de `baseline/Audit.csproj` y `draft/Audit.csproj`.

Ejecución final: `node .tmp/scrum485-implementation/auditoria-regresion/ejecutar.cjs`. Estos comandos usan archivos locales temporales; no son una nueva tarea CI ni sustituyen el runner oficial. El resultado es **changes_required**, aunque ambos proyectos compilen.

Antes de aplicar deben corregirse REG-01..03, resolverse REG-04/05 y demostrarse los controles de los demás frentes. Las 35 tareas nuevas continúan pendientes; esta auditoría no se marca como implementación ni aceptación E2E. Publicación sigue detenida y no se solicita autorización de escritura para este borrador mientras conserve los bloqueantes.
