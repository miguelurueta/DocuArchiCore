# RQ-28 — Matriz negativa backend

Continuidad de SCRUM-485 del2026-11-06, tras la [corrección de Failure](46-E2E-Negativa-Expediente-Obligatorio-RQ28.md#corrección-posterior-del-error-de-nombre). Complementa las [cuatro altas positivas](44-E2E-Ambos-Vinculos-Y-Matriz-Backend.md) y la [revisión backend](45-Revision-Final-Backend-RQ28.md). Conserva las evidencias anteriores y la restricción de no modificar React.

## Alcance y secuencia

El arnés existente se amplió con casos explícitos de expediente y relacionados. Cada caso parte de una copia de la entrada positiva Ambos, conserva sus identidades válidas restantes y altera únicamente la selección que debe rechazarse, además del asunto técnico único. El caso de modalidad3 sin referencias cambia también esa modalidad explícita. No se envían peticiones válidas de alta.

El ejecutor de matriz inicia cada caso por separado, espera su reconciliación y se detiene si falla una comprobación. Cada POST tiene una intención durable propia; una intención existente impide repetirlo antes de login o consultas. No hay reintentos de POST ni liberación de activos. Los fixtures0135–0138 deben continuar pendientes1 con sus documentos/tareas originales. La ejecución usa login, API Production y las bases DA/WF de pruebas actuales, sin Docker.

```powershell
node Tools/e2e-agent/run-scrum485-modalidad-negative-matrix.cjs --current-test-db
node Tools/e2e-agent/run-scrum485-modalidad-negative-matrix.cjs --current-test-db --live --authorize-negative-matrix
```

El preflight no envía POST. La opción live exige habilitación expresa, comprueba binarios coincidentes y ejecuta una solicitud inválida por caso disponible. Los argumentos técnicos no sustituyen la autorización del usuario, dada aquí mediante «continua con el flujo» para continuar la matriz backend.

## Casos

| Caso | Condición | Resultado |
|---|---|---|
| Expediente con identidad negativa | ID=-1, referencia0082 válida | HTTP400 / `RADICACION_EXPEDIENTE_INVALID`;18controles |
| Expediente sin identidad | Texto sin ID, referencia0082 válida | HTTP400 / `RADICACION_EXPEDIENTE_INVALID`;18controles |
| Expediente inexistente | ID positivo cuya ausencia se consultó previamente | HTTP400 / `RADICACION_EXPEDIENTE_NOT_FOUND`;18controles |
| Expediente no activo | Se busca un expediente existente con código canónico | Sin fixture; cero POST, no ejecutado |
| Relacionado inexistente | Consecutivo ausente en índice general, expediente647 válido | HTTP400 / `RADICACION_RELACION_NOT_FOUND`;18controles |
| Identidad relacionada cruzada | Consecutivo0082 con ID de documento1028 | HTTP400 / `RADICACION_RELACION_INCONSISTENT`;18controles |
| Identidad relacionada negativa | ID hijo=-1, expediente647 válido | HTTP400 / `RADICACION_RELACION_INVALID`;18controles |
| Relacionado sin referencias | Modalidad3 explícita y lista vacía, expediente647 válido | HTTP400 / `RADICACION_RELACION_REQUIRED`;18controles |

Resultado: siete rechazos nuevos aprobados, siete POST y cero altas. Cada ejecución aprobó18controles, con capturas y consecutivos idénticos. El octavo caso planificado no se ejecutó por falta de fixture. No se suman estos126controles como pruebas unitarias únicas.

El rechazo anterior de expediente obligatorio ausente permanece separado en46 y no se repite. Esta selección no pretende ejecutar todas las combinaciones de campos inválidos, todos los trámites ni todas las ramas de proveedor.

## Invariantes y límites

Cada rechazo ejecutado exige HTTP400, `success=false`, `data=null`, código y mensaje funcional compatibles, metadata Production y el mismo RequestId en respuesta y evento estructurado. Se comprueban duración no negativa y actor Gestión141; respuesta y evento no deben contener el asunto técnico, las referencias de entrada ni los sentinelas de SQL/rutas/token comprobados. No se publican requests privados, credenciales o logs crudos.

Se comparan hashes de capturas antes/después: consecutivos, conteos de seis tablas DA y tres WF, documentos de referencia y las cuatro altas anteriores, expediente647, estados DA y tres grupos de filas Workflow. La ampliación incluye también las filas existentes de relaciones y del índice general de los documentos observados. Una búsqueda por el marcador único confirma cero altas; los estados307–310 conservan pendiente1 y tareas1120–1123. El resultado acredita estas capturas concretas, no una auditoría de toda la base.

El caso de expediente no activo permanece pendiente: la consulta no encontró una fila con estado distinto de1 y código canónico no vacío. No se crea, cierra ni deshabilita un expediente para forzar la prueba. El runner de matriz devuelve1 cuando falta esta precondición, aunque los otros rechazos pasen; no equivale a un PASS completo ni a un rechazo HTTP fallido.

Los negativos de negocio no inyectan errores de proveedor ni un rollback Q04. Esas comprobaciones conservan sus pruebas y evidencia propias en45. Las24referencias de código/prueba/resultado de los ocho requisitos ERR vigentes se verificaron por hash, sin convertir esta matriz en una aprobación universal del endpoint.

## Comprobación adicional de expediente inactivo con HTTP y SQL reales

Se amplió `ExpedienteHttpProductionConSqlRealRechazaSinAltaYPersisteSeleccionValida`, que antes recorría solo expediente ausente0 y válido90. Ahora también recorre el inactivo91 que ya prepara su fixture. El host verifica Production, usa controller/servicio/lector de Expedientes/repositorio reales y serializa la respuesta HTTP. La autenticación y las otras dependencias preparatorias siguen siendo de prueba; no se presenta como E2E de login real sobre las bases DA/WF de negocio.

La fábrica existente crea un esquema MySQL propio `scrum485_activos_<GUID>` por escenario, reemplaza el Database de la conexión y valida ese nombre antes de limpiarlo. No cambia el estado de ningún expediente de negocio. El fixture contiene90activo y91inactivo; el escenario válido crea una fila documental de prueba en su esquema aislado y los rechazos no crean ninguna.

Resultado: **un test aprobado, cero fallos y cero omisiones, con tres escenarios dentro del test**. Ausente e inactivo devuelven400 con `RADICACION_EXPEDIENTE_REQUIRED` y `RADICACION_EXPEDIENTE_NOT_AVAILABLE`; válido devuelve200 y conserva código canónico. Se comprueban filas documentales/general/estadoDA, ambos consecutivos, ausencia de respuesta/auditoría, conservación del estado/código del expediente91 y correlación de rechazo con su log. También se conserva `data=null`, el código/mensaje y Stage=`validation`.

Comando y resultado, hashes y límites se conservan en [la comprobación SQL/HTTP](Evidencias/rq28-expediente-inactivo-http-sql.json). La prueba se compiló con `BuildProjectReferences=false` y DLL productivas existentes; no se reconstruyó todo el workspace. No hubo cambios C# de producción ni nuevas pruebas sobre los cuatro radicados ya conservados.

El escenario de expediente inactivo sobre datos de negocio actuales sigue no ejecutado. La especificación exige su rechazo y dispone ahora de esta evidencia HTTP/SQL aislada adicional, además de las pruebas anteriores. No se añade como obligación crear o cerrar un expediente de negocio para continuar el cierre; la omisión se conserva expresamente y no se sustituye por una E2E aprobada.

## Trazabilidad y traspaso

El [resumen de matriz](Evidencias/rq28-negativos-matriz-resumen.json) enlaza los informes sanitizados por caso, preflights, comandos, fuentes y versiones de los arneses. La versión original de46 se conserva [byte a byte](Evidencias/arnes-negativo-expediente-version-original.cjs.txt), con SHA256 idéntico al registrado entonces. El archivo Tools del mismo nombre corresponde ahora al arnés ampliado; no se reescribe el resultado histórico.

La revisión de código contrastó el orden expediente → relacionados → modalidad y la factory utilizada por el controller existente. No se modificaron C#, DTOs, modelos, DI o contratos. Los dos ejecutores JavaScript son herramientas de prueba y quedan fuera del inventario productivo C# de27archivos/517símbolos; sus fuentes/hashes se conservan en evidencia. La validación DOC sigue siendo local y estructural, sin añadir tareas a CI.

Se actualizó el [prompt frontend](PromptFront/01-separar-clasificacion-y-modalidad-radicacion.md): el backend del checkout ya deriva1/2/3/3, pero esto no acredita su disponibilidad en un despliegue publicado. La inspección de solo lectura confirma que el mapper React todavía copia Interna/Externa a modalidad y que los fallbacks de `plantillaId` aún usan `IdTipoPlantillaRdicado`. El prompt-review pasó sin bloqueantes; valida texto, no implementación ni navegador. No se modificó el repositorio React.

La tarea30.13 permanece parcial por la aceptación/interfaz correspondientes; la variante inactiva con datos de negocio queda como cobertura no ejecutada, con su comprobación HTTP/SQL aislada documentada arriba.30.8–30.11 siguen como traspaso detenido;30.16 y20.5 requieren la revisión e integración con commits vigentes.10.5–10.6 continúan pendientes, sin levantar la detención de publicación ni autorizar merge.


## Confirmación posterior del trabajo frontend

El usuario indicó que React no se puede trabajar aquí y que las tareas ya se realizaron con otro agente.30.8–30.11 quedan marcadas completadas externamente por esa confirmación, conservada en [su registro](Evidencias/rq28-frontend-cierre-externo-usuario.json). No se accedió al repositorio React ni se ejecutaron allí cambios o pruebas durante esta actualización. La inspección y el estado de traspaso descritos antes son antecedentes anteriores a esta confirmación; no se presentan como estado actual del checkout externo.

Progreso vigente:154/159tareas completas. Quedan10.5,10.6,20.5,30.13 y30.16; revisión/integración y aceptación final conservan sus requisitos. La declaración del usuario cierra el trabajo frontend, sin atribuir a este coordinador sus commits, resultados de pruebas ni una nueva aprobación de publicación.
