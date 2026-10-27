# E2E real de almacenamiento de SCRUM-451

Se reutilizan el fixture positivo de SCRUM-267, derivado de SCRUM-250, y `Tools/e2e-agent/src/cli.js e2e-agent --flow auto`. La referencia histórica es [09-E2E de SCRUM-267](../../../../Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-267-Stable-Storage-Contract/09-E2E.md). Los resultados históricos permanecen separados de las ejecuciones de SCRUM-451.

La utilidad `Tools/e2e-agent/run-scrum451-real.cjs` prepara el proceso local y comprueba la persistencia; delega las peticiones al recorrido existente. Usa la configuración local de SCRUM-267 y sus credenciales por variables de entorno, sin incluirlas en esta evidencia. Requiere los binarios actuales de DocuArchi.Api y MySQL local. El PDF real tiene 231 bytes y SHA-256 `16eef7e6bb5d83119424fc3fc468d07872c4e763d504038e24dbe002b3474467`.

Desde la raíz:

```powershell
node Tools/e2e-agent/run-scrum451-real.cjs --live
node Tools/e2e-agent/run-scrum451-real.cjs --live --enabled
node Tools/e2e-agent/run-scrum451-real.cjs --live --enabled --engine-unavailable
```

Cada ejecución realiza login y seis peticiones: init, PUT chunk, status, complete, POST almacenamiento y DELETE temporal. Se exige HTTP 200 en el almacenamiento y se inspecciona la desaparición de su directorio temporal. El DELETE adicional devuelve 400 cuando la fase física ya consumió y eliminó la sesión; el clasificador genérico lo considera respuesta de negocio. Por eso su PASS se complementa con la comprobación física del temporal, sin presentar ese DELETE como HTTP 200.

Con integración habilitada, el proceso recibe un scope único por variables de entorno. Se crea una política temporal para ese scope y se clona el perfil PDF existente con una clave propia y source_kind `stored_document`. No se modifica ninguna política o perfil preexistente. Al finalizar se retiran ambos registros temporales. El worker OCR permanece detenido. La variante de motor inaccesible configura las rutas de Tesseract, OCRmyPDF y Ghostscript hacia un ejecutable inexistente, comprobando su ausencia; conserva activa la metadata de motor/perfil necesaria para admitir la intención.

La frase anterior describe las primeras corridas conservadas como evidencia histórica. La revisión final corrigió la búsqueda de perfil para reutilizar el routing OCR existente por extensión. El ejecutor final clona el perfil con su source_kind original `pdf`, cambiando únicamente la clave para aislar la prueba. La corrida final `standard-profile-final`, documento CORRESPO/10052, pasó con ese perfil estándar y ejecutables OCR inexistentes; su evidencia incluye hashes de los cinco ensamblados cargados. No se exige crear un perfil de tipo `stored_document` al configurar esta fase.

Se consulta la intención creada en MySQL, su manifiesto y sus archivos. Se exige una única intención `ready`, vínculo al manifiesto y versión coincidentes, registro documental presente, XML propio existente y tamaño/SHA-256 coincidentes entre admisión, manifiesto y PDF físico. Los documentos almacenados y sus intenciones se conservan como evidencia de prueba; el proceso API de cada ejecución se detiene al terminar.

Los JSON sanitizados se guardan en `Evidencias/e2e-storage-*.json`, junto con un índice que identifica informes originales, comandos y límites. No se copian configuraciones locales, JWT ni respuestas de login.

Resultados observados el 27 de octubre de 2026:

| Caso | POST almacenamiento | Duración de esa petición | Persistencia y archivos |
| --- | --- | --- | --- |
| Integración y OCR deshabilitados | HTTP 200 | 427 ms | Recorrido existente completado; temporal ausente |
| Integración habilitada, worker detenido | HTTP 200 | 530 ms | CORRESPO/10043; intención 1 ready, manifiesto 1, XML y PDF de 231 bytes con SHA-256 esperado |
| Integración habilitada, ejecutables OCR inexistentes | HTTP 200 | 595 ms | CORRESPO/10047; intención ready y manifiesto coincidentes, XML/PDF verificados, cero jobs de procesamiento para ese documento, temporal ausente |

Son mediciones individuales del PDF pequeño, sin calentamiento ni control estadístico: no establecen una diferencia de rendimiento. Cada informe registra seis peticiones ejecutadas, cero datos faltantes y cero fallos según el clasificador genérico, con la salvedad del DELETE descrita arriba. Los dos casos ejecutados con la utilidad final incluyen hash del ejecutor y binario API. El primer caso habilitado conserva su evidencia original y el comando temporal usado antes de trasladar la preparación a la utilidad reutilizable.

Estos casos verifican almacenamiento real con integración deshabilitada, habilitada con worker detenido y ejecutables OCR inaccesibles. No acreditan recuperación después de matar el proceso durante copia múltiple, concurrencia representativa, hooks de todas las mutaciones ni aprobación arquitectónica final.
