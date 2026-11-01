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

Comandos y resultados sanitizados con hashes figuran en [Evidencias/pruebas-finales-sanitizadas.json](Evidencias/pruebas-finales-sanitizadas.json). La suite ampliada pasó y la revisión LEG con -Verify aprobó nueve miembros afectados. La validación DOC pasó sobre 72 símbolos, cuatro diagramas y tres casos de uso del alcance. ERR-01..08 tiene evidencia focal por requisito; el E2E real posterior pasó y la revisión global debe vincular los commits y la publicación efectivos. No declarar aceptación integral mientras permanezcan pendientes.

El intento inicial se detuvo antes del login/alta por falta de configuración explícita SCRUM-485. Se conserva como antecedente en [e2e-precondiciones.json](Evidencias/e2e-precondiciones.json); ese bloqueo no demuestra ausencia de infraestructura. La revisión posterior encontró configuración local, credenciales, lector MySQL y launchers existentes. Los intentos de clonación temporal detectaron diferencias del fixture y no aprobaron el E2E.

El usuario indicó usar las bases actuales del equipo de pruebas para reutilizar los datos en otros escenarios. El launcher `Tools/e2e-agent/run-scrum485-real.cjs` inicia una API completa en Production con las conexiones DA/WF locales existentes, JWT y DI originales, workers OCR/Office y volcado E2E desactivados. Comprueba que las DLL cargadas de Services/Repository coincidan con los binarios de sus checkouts limpios y registra sus commits/hashes. La API conserva los cambios locales preexistentes declarados en su procedencia.

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e:scrum485 -- --live --current-test-db
```

El escenario `test/scrum485PropietarioInicialRadicacion.live.e2e.test.js` usa login real y crea únicamente un alta nueva con marcador propio. Lee el contexto real del actor/destinatario, comprueba persistencia y conserva los IDs para continuar otras pruebas. Por defecto retiene esos registros por instrucción del usuario. Las conexiones y el request permanecen en archivos/variables locales; los informes sanitizados se separan por ejecución. No modifica configuración ni tareas históricas. El runner requiere habilitación explícita y documenta fallos parciales sin compensaciones automáticas.

El E2E real pasó: HTTP 200, un caso aprobado, cero fallidos y cero omitidos. Se comprobó propietario Workflow 137 y actividad 91 del actor Gestión 141, con responsable destinatario Gestión 144 (Workflow 135, actividad 115). La evidencia ejecutada, commits y hashes están en [e2e-base-local-actual.json](Evidencias/e2e-base-local-actual.json).

El alta se conserva para ampliar pruebas: radicado interno 991, estado Radicación 272 y tarea Workflow 1088; marcador `SCRUM485-2a6af263-72a3-4156-ae8a-28863a066d3f`. Estos identificadores corresponden al fixture nuevo. Ejecutar el archivo Node sin habilitarlo produce una omisión y no acredita aceptación. Esta prueba HTTP no utiliza navegador ni demuestra terminación/envío completo.
