# Pruebas y estado de aceptación — SCRUM-485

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

Comandos y resultados sanitizados con hashes figuran en [Evidencias/pruebas-finales-sanitizadas.json](Evidencias/pruebas-finales-sanitizadas.json). La suite ampliada pasó y la revisión LEG con -Verify aprobó nueve miembros afectados. La validación DOC pasó sobre 72 símbolos, cuatro diagramas y tres casos de uso del alcance. ERR-01..08 tiene evidencia focal por requisito; la revisión arquitectónica global permanece pendiente del E2E real y cierre de commits/publicación. No declarar aceptación integral mientras permanezcan pendientes.

El inventario E2E inicial no encontró cobertura específica SCRUM-485. Se solicitó el entorno de pruebas donde se pueda crear/limpiar un radicado nuevo; no se utilizan tareas históricas ni se presenta el host con autenticación de prueba como login real.

El intento habilitado con RUN_SCRUM485_LIVE_E2E=1 se detuvo en precondiciones: no están declarados aislamiento, configuración e inputs SCRUM-485. La configuración existente apunta a http://localhost:5001 y tiene login configurado, pero no prueba aislamiento ni procedencia del proceso/binario. No se ejecutaron login, alta ni SQL del escenario sobre ese destino. Resultado: bloqueado, no aprobado; evidencia en [e2e-precondiciones.json](Evidencias/e2e-precondiciones.json).

Escenario preparado: Tools/e2e-agent/test/scrum485PropietarioInicialRadicacion.live.e2e.test.js. `node --check` pasó; su descubrimiento sin habilitación informó una omisión, no un PASS. Para ejecución real requiere RUN_SCRUM485_LIVE_E2E=1, SCRUM485_ISOLATED_TARGET=1, SCRUM485_CONFIG_PATH y SCRUM485_INPUTS_PATH, además de las conexiones DA/WF en variables locales. El archivo de inputs declara origen aislado, commits del binario revisado, dump desactivado, tablas de plantilla/ruta y request sin vínculos históricos. El runner verifica login real, relaciones y contexto distintos A/B, filas nuevas, propietario/actividad/destinatario y limpieza acotada; no restaura consecutivos globales. Debe comprobarse la procedencia del proceso/binario antes de ejecutar; declarar un SHA en inputs no la demuestra por sí solo.

Validación local reproducible después de compilar: preparar los metadatos con [Preparar-Referencias-Documentales.ps1](Evidencias/Preparar-Referencias-Documentales.ps1) usando el SDK/runtime revisado y ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:docs-validate-local -- -ConfigPath Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/documentation-local.json
```

El contrato fija hashes del código y DLL locales; un cambio de SDK, fuentes o referencias exige volver a contrastar el inventario, sourceDigest y evidencias. No se agrega esta tarea a CI.
