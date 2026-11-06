# Pruebas y estado de aceptación — SCRUM-485

Seguimiento de política: [13pruebas directas del GET aprobadas](50-Captura-302-Y-Bloqueo-Consumidor-React.md), cero fallos u omisiones. Esa clase no figuraba en las873pruebas anteriores; tampoco observa serialización HTTP o UI. El cuerpo exacto302 aportado por el usuario es rechazado por el parser React actual; control camelCase aceptado solo en memoria. No se acredita corrección externa, aceptación de navegador ni envío real.

Resultado vigente de la [combinación485+487](49-Integracion-Compatible-Y-Paquete-QA.md): 842 aprobadas y una omitida en la suite conjunta; otras31 aprobadas de Workflow MySQL. Total de estas dos ejecuciones: 873 aprobadas, cero fallos, una omitida por Docker. Release, publicación local, doctor y LEG133 aprobados; fuentes y commits identificados. No se suman a las ejecuciones históricas como casos únicos. Aceptación funcional y adopción en ramas/PR pendientes; no levanta la detención de publicación.

Antecedente de la [validación aislada48](48-Revision-Incremental-Y-Preparacion-Publicacion.md): solución Release y restores locked aprobados;312pruebas correctas, cero fallos y una omitida de Docker, sobre313resultados. Fixtures SQL propios habilitados, sin filas de negocio. LEG93 corresponde al diff SCRUM-485 aislado; el anterior132 correspondía al checkout combinado y no se suma. Comandos, fuentes/checkpoints, TRX y exclusiones: [reporte](Evidencias/rq28-integracion-aislada.json).

30.13 cierra la ejecución técnica de la matriz con aceptación manual separada;30.16 cierra la revisión incremental backend. La aceptación funcional e integración final continúan en20.5. La confirmación del usuario cierra externamente30.8–30.11, sin atribuir pruebas React a este coordinador. Los resultados anteriores se conservan como antecedentes de sus respectivos alcances.

Evidencia adicional posterior: [E2E real negativa y positiva del trámite295](27-E2E-Real-Expediente-Obligatorio-295.md), nueva alta 2600456700114 asignada0 con expediente647;22 comprobaciones aprobadas y0113 conservado pendiente. La ejecución negativa anterior se mantiene como antecedente de su propio alcance.


Actualización vigente de expediente relacionado: el alta exige selección si obliga_exp_radicado=1, valida cualquier ID informado y persiste el código resuelto desde DA. Conserva ausencia opcional, cero dinámico, modos de envío y contrato HTTP. Resultado final: 304 focales y 24 SQL local aprobadas; API completa con login real valida cinco rechazos sin altas ni cambios del0113. LEG68 y DOC447 símbolos/cuatro diagramas/ocho casos. [Detalle, evidencia y límites](26-Expediente-Relacionado-Obligatorio-Y-Validado.md).

Las ejecuciones anteriores se conservan como antecedentes de sus respectivas fuentes y alcances.


Actualización vigente de soporte documental, 2026-11-03: modalidad backend 3 omite solicitud y auditoría de respuesta, confirma plantilla 7 atómicamente y emite advertencia no bloqueante si requiere_respuesta=1. Código probado con 234 focales y 22 MySQL local; cinco omisiones de entorno explícitas. E2E 2600456700112 comparada con 0110: alta, pendiente, toma, política, cierre y replay, estado final 2 sin tarea ni respuesta. La política se habilitó solo en el proceso temporal de prueba. Inventario: 380 símbolos/17 archivos, cuatro diagramas/siete casos; LEG: 63 miembros. [Detalle, comandos, evidencias y límites](24-Implementacion-Soporte-Sin-Solicitud-Respuesta.md).

Los resultados anteriores que siguen son antecedentes de sus respectivas ejecuciones; no sustituyen esta validación vigente.


Analisis de regresion de politica modalidad 3: simulacion aislada aprobada, 214 comprobaciones/144 combinaciones/nueve escenarios MySQL; la aplicacion no fue modificada. Baseline actual: 58 PASS y un fallo de host por Azure.Communication.Email ausente. No se certifica cero regresion ni el parche futuro. [Alcance, riesgos y condiciones](23-Revision-Regresion-Politica-Soporte-Sin-Respuesta.md).


E2E adicional modalidad 3, 2026-11-03: legacy 2600456700110 frente a moderno 2600456700111, sin tarea Workflow y con respuesta/auditoria. Resultado: 28 comprobaciones aprobadas, una fallida por Flag_Flow 7 frente a 2. Referencia 0110 paso de activo a pendiente mediante la API como preparacion explicita; nuevo 0111 queda activo. No se declara paridad completa ni se reparan los datos. [Hallazgo, preparacion y limites](22-E2E-Soporte-Documental-Legacy-0110.md).


E2E adicional de ruta, 2026-11-03: legacy 2600466700108 frente a moderno 2600466700109, tarea 1100. Registro y conectores HTTP 200; 23 comprobaciones aprobadas. Se conserva una diferencia literal de flujo 0 frente a NULL en RAD_GESTION, revisada sin fallo funcional demostrado. [Resultado y limites](21-E2E-Ruta-Sin-Flujo-Legacy-0108.md).


Actualización vigente 2026-11-03: nodo inicial corregido en alta y pendientes; respuesta opcional validada desde backend; marcador 1 limitado a gestión de Radicación, modalidad 2. Resultado: 212 focales, 18 MySQL local y 21 comprobaciones E2E reales aprobadas; radicado nuevo 2600466700107, tarea 1098. Inventario: 371 símbolos; LEG: 60 miembros. [Detalle, evidencia y límites](20-Correcciones-Nodo-Respuesta-Y-Marcador.md). SCRUM-487 y la matriz restante conservan la aceptación integral pendiente. Las ejecuciones anteriores que siguen abajo son antecedentes, no la verificación de esta retoma.


Estado 2026-11-02: la sección final de este documento registra las fuentes ampliadas aplicadas: 153 focales y 11 MySQL local aprobadas. La comparación E2E real ya se ejecutó: 37 comprobaciones aprobadas y siete diferencias residuales; véase [resultado comparativo](13-E2E-Real-Comparacion-Legacy.md). Las tablas y el relato anteriores a esa sección conservan los resultados originales: los 133 PASS y el E2E previo no acreditan las ocho correcciones. La reproducción equivalente de 0100 fue HTTP 400 por TipoRadicado cero, sin alta nueva; se conserva el campo moderno válido y ese rechazo no se presenta como aceptación positiva.

| Verificación ejecutada | Resultado observado | Límite |
|---|---|---|
| Base previa de registro/persistencia | 60 aprobadas | Código previo a la corrección; no aceptación |
| Focales de registro/grupo, incluida respuesta HTTP Production | 67 aprobadas, 0 omitidas | Dependencias de persistencia dobladas explícitamente en HTTP |
| PropietarioIntegracion_MysqlRealConservaActorRespuestaYRechazoSinFilas | 1 aprobada en MySQL 5.7/Testcontainers, 0 omitidas | Configuración/plantillas/campos doblados; identidad/cuenta/grupo y todas las escrituras DA/Workflow reales |
| Suite final ampliada de registro, autorización, HTTP y regresiones | 133 aprobadas, 0 fallidas, 0 omitidas | Incluye la integración anterior, causa del grupo y TomarSharedDiagnosticTests; no sumar fases previas como casos nuevos |
| Regresión adicional TomarSharedDiagnosticTests | 1 aprobada, 0 omitidas | Binario del build final previo; ninguna fuente C# modificada entre ejecuciones |

La integración verificó propietario 901/actividad 18 del actor de prueba, destinatario 33 y actor Gestión 10/radicador 55 en la respuesta, vínculo de tarea correcto, selección no nula y marcador cero. Verificó grupo/ruta deshabilitados y actividad de otra ruta, rechazo de identidad ambigua y grupo bloqueado sin filas adicionales, consecutivo sin avance en rechazos y causa MySQL preservada en fallo de esquema. Estos IDs pertenecen a fixtures del contenedor, no a reglas de negocio.

La revisión final añadió un caso HTTP de causa del grupo: conserva Operation=validar-grupo-actividad-ruta y TechnicalCode=WORKFLOW_ACTIVITY_QUERY_FAILED en vez de atribuirlo a consulta de identidad. Se repitió el build y la suite final completa con esa corrección.

Los fixtures DA usan builders reales y tablas mínimas generadas según sus valores/tipos, no una copia del DDL productivo. La primera ejecución detectó un nombre de ruta incoherente en el fixture; se corrigió el seed y se repitió la prueba con éxito. No se alteró lógica productiva para acomodar la prueba.

Comandos y resultados sanitizados con hashes figuran en [Evidencias/pruebas-finales-sanitizadas.json](Evidencias/pruebas-finales-sanitizadas.json). La suite ampliada pasó y la revisión LEG con -Verify aprobó nueve miembros afectados. La validación DOC pasó sobre 72 símbolos, cuatro diagramas y tres casos de uso del alcance. ERR-01..08 tiene evidencia focal por requisito; el E2E real posterior pasó y la revisión global debe vincular los commits y la publicación efectivos. No declarar aceptación integral mientras permanezcan pendientes.

El intento inicial se detuvo antes del login/alta por falta de configuración explícita SCRUM-485. Se conserva como antecedente en [e2e-precondiciones.json](Evidencias/e2e-precondiciones.json); ese bloqueo no demuestra ausencia de infraestructura. La revisión posterior encontró configuración local, credenciales, lector MySQL y launchers existentes. Los intentos de clonación temporal detectaron diferencias del fixture y no aprobaron el E2E.

El usuario indicó usar las bases actuales del equipo de pruebas para reutilizar los datos en otros escenarios. El launcher `Tools/e2e-agent/run-scrum485-real.cjs` inicia una API completa en Production con las conexiones DA/WF locales existentes, JWT y DI originales, workers OCR/Office y volcado E2E desactivados. Comprueba que las DLL cargadas de Services/Repository coincidan con los binarios de sus checkouts limpios y registra sus commits/hashes. La API conserva los cambios locales preexistentes declarados en su procedencia.

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e:scrum485 -- --live --current-test-db
```

El escenario `test/scrum485PropietarioInicialRadicacion.live.e2e.test.js` usa login real y crea únicamente un alta nueva con marcador propio. Lee el contexto real del actor/destinatario, comprueba persistencia y conserva los IDs para continuar otras pruebas. Por defecto retiene esos registros por instrucción del usuario. Las conexiones y el request permanecen en archivos/variables locales; los informes sanitizados se separan por ejecución. No modifica configuración ni tareas históricas. El runner requiere habilitación explícita y documenta fallos parciales sin compensaciones automáticas.

El E2E real pasó: HTTP 200, un caso aprobado, cero fallidos y cero omitidos. Se comprobó propietario Workflow 137 y actividad 91 del actor Gestión 141, con responsable destinatario Gestión 144 (Workflow 135, actividad 115). La evidencia ejecutada, commits y hashes están en [e2e-base-local-actual.json](Evidencias/e2e-base-local-actual.json).

El alta se conserva para ampliar pruebas: radicado interno 991, estado Radicación 272 y tarea Workflow 1088; marcador `SCRUM485-2a6af263-72a3-4156-ae8a-28863a066d3f`. Estos identificadores corresponden al fixture nuevo. Ejecutar el archivo Node sin habilitarlo produce una omisión y no acredita aceptación. Esta prueba HTTP no utiliza navegador ni demuestra terminación/envío completo.

## Ampliación implementada — 2026-11-02

Resultado final contra los proyectos y binarios de los repositorios aplicados: **153/153 focales y 11/11 MySQL local, cero fallos y cero omisiones**. Compilación completa: cero errores; existen advertencias preexistentes y de nulabilidad, por lo que no se afirma compilación sin advertencias.

Evidencia con comandos, nombres de pruebas, contadores, fuentes y ensamblados: [verificacion-fuentes-finales-2026-11-02.json](Evidencias/verificacion-fuentes-finales-2026-11-02.json). El runner oficial ejecuta servicios, builders, transacciones, toma, propietario, fecha, HTTP Production y calendario. La selección excluye expresamente PropietarioIntegracion_, que usa el fixture Docker anterior; no se presenta como integración aprobada u omisión aceptada. La nueva integración MySQL se ejecutó separadamente contra la instancia actual del equipo.

Los once casos usan MySQL 5.1.37-community, InnoDB y esquemas efímeros propios, sin Docker ni cambios en filas históricas. Son fixtures focales: parte de sus tablas se construye desde los builders y no constituye un contraste independiente de todo el DDL de negocio. El contraste independiente posterior sobre las tablas reales se registra en 13-E2E-Real-Comparacion-Legacy.md para RADICADO dinámico, identidades, fechas WF y auditoría. Se probaron las tres combinaciones concurrentes, contextos distintos, rollback de Q03/Q07, vínculo 2 a 7 y fallo de marcador incompatible.

Las pruebas HTTP usan Kestrel real, Production, controllers y serialización existentes; autenticación y persistencia se doblan explícitamente. Comprueban causas conocidas/desconocidas, resultados fallidos sin excepción, rollback secundario, commit indeterminado, sanitización y correlación. Son pruebas de contrato HTTP, no E2E con JWT/base de negocio. Vencimiento HTTP cubre cinco casos de calendario con entradas explícitas.

LEG -Verify pasa para 57 miembros nuevos/modificados contra los HEAD originales de los hermanos. DOC valida localmente 370 símbolos, cuatro diagramas requeridos y seis casos. No se agregó CI. La revisión estructural no demuestra por sí sola fidelidad completa del comportamiento ni todos los casos de uso.

El E2E exitoso relatado arriba es el antecedente del propietario inicial. No acredita estas ocho correcciones. La E2E comparativa posterior sí se ejecutó y se conserva separadamente en 13-E2E-Real-Comparacion-Legacy.md, declarando las dos diferencias de entrada modernas. PLACA no se vincula a interna/externa; la asociación y el supuesto defecto de modalidad del diagnóstico anterior se retiran por la aclaración del usuario. Sus datos se validarán como los de cualquier campo dinámico de la plantilla. Publicación y merge continúan detenidos.


## Retoma E2E de entrada comparable

Se ejecutaron dos casos negativos reales adicionales, con Production/login/JWT y DA/WF locales: EXTERNA e INTERNA sin PLACA, ambos HTTP 400 únicamente por ese campo y sin cambios en los contadores de ocho tablas. Evidencia: [e2e-comparable-negativos-2026-11-02.json](Evidencias/e2e-comparable-negativos-2026-11-02.json). No se suman a las 153 focales ni se presentan como aceptación del alta positiva. El diagnóstico previo de dependencia PLACA/modalidad continúa retirado.


Actualización de auditoría posterior: se confirmaron dos problemas de compatibilidad con consumidores legacy, marcador inicial en Workflow ENLASE y fecha de auditoría incompleta. Los 37 PASS originales no los cubrían; no declarar que todos los registros quedaron correctos. Véase [14-Auditoria-Tablas-Legacy-Vs-Moderno.md](14-Auditoria-Tablas-Legacy-Vs-Moderno.md) y su reporte por columna. La revisión integral y la publicación permanecen detenidas.


Corrección posterior aplicada: [fecha completa de auditoría](15-Correccion-Fecha-Auditoria-Legacy.md), con 59 pruebas focales aprobadas y 20 comprobaciones reales sobre 0103/tarea 1094. La [dependencia del marcador con terminación](16-Dependencia-Marcador-Con-Terminacion.md) queda explícita; no se ha aplicado el marcador 1 ni resuelto ese hallazgo. Los resultados históricos anteriores no se reescriben.


Nuevo caso de matriz ejecutado: [flujo 22/trámite 298](17-E2E-Flujo-22-Factura-Contratacion-Servicio.md), HTTP 400 con alta parcial 0105/tarea 1096; inspección posterior 16 PASS/5 FAIL y preview 409. Se mantienen abiertos los dos defectos nuevos del alta y el marcador previo. No se modificó lógica de aplicación para este caso.


Actualización RQ-26 implementada: [29 — traspaso automático modalidad1](29-Implementacion-Traspaso-Automatico-Workflow.md). Incluye contrato de fallo parcial con identidad DA, recuperación idempotente, E2E real2600456700115/tarea1102, regresión y limitaciones. Las conclusiones de la revisión previa se conservan como antecedente.

Actualización RQ-28 del2026-11-06: [46 — negativo real de expediente obligatorio](46-E2E-Negativa-Expediente-Obligatorio-RQ28.md). Un POST con autenticación/API Production y DA/WF reales devolvió400/RADICACION_EXPEDIENTE_REQUIRED;16controles aprobados, cero altas y capturas/consecutivos intactos. Se conserva el fallo de infraestructura anterior con cero POST y la comprobación de guarda contra reenvío. Complementa las cuatro altas positivas0135–0138, sin repetirlas ni acreditar React, otros negativos o aceptación global. La evidencia de45 permanece histórica e intacta.

Continuidad RQ-28: [47 — matriz negativa backend](47-Matriz-Negativa-Backend-RQ28.md). Siete rechazos reales adicionales, HTTP400 y18controles por caso: expediente negativo/texto sin identidad/inexistente y relacionado inexistente/cruzado/negativo/sin referencias. Siete POST, cero altas y capturas DA/WF intactas; las cuatro altas previas conservan pendiente1. Expediente no activo con código canónico queda sin ejecutar por falta de fixture, con cero POST: el exit1 global de la matriz expresa esa precondición pendiente. Sin nuevas altas válidas ni implementación React; no completa30.13 ni aprueba publicación.
