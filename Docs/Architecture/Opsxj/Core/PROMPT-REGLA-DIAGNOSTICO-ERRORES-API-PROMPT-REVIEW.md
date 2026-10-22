# PROMPT: Regla transversal de diagnostico de errores API en opsxj prompt-review

## ROL ESPERADO

Actuar como ingeniero senior de tooling PowerShell y arquitectura backend .NET. Implementar una regla documental para agentes y su verificacion automatizada en el revisor de prompts. Distinguir lo que puede comprobarse en texto de lo que requiere revisar codigo o ejecutar pruebas. Este documento es una tarea para implementacion posterior; su creacion no activa la regla.

## OBJETIVO

Extender `opsxj prompt-review` para exigir que los prompts de APIs nuevas o cambios al manejo de errores contemplen diagnostico tecnico sanitizado, correlacion, preservacion de la causa y compatibilidad del consumidor. Publicar una fuente normativa unica y enlazarla desde las instrucciones de agentes y plantillas aplicables para que la regla se conozca antes de ejecutar el validador.

No implementar ni migrar las APIs de negocio como parte de esta tarea. El resultado es tooling, instrucciones, documentacion y pruebas del revisor.

## CONTEXTO

El incidente `EXPEDIENTE_CREATE_FAILED` evidencio que una respuesta puede tener RequestId y un mensaje generico sin aportar diagnostico util al navegador. El backend registra la excepcion, pero recuperar sus detalles en IIS puede depender de una captura de emergencia. Almacenamiento ya separa mensaje tecnico sanitizado y mensaje de usuario; creacion de expediente necesita preservar ademas el significado de los campos existentes.

Referencias obligatorias:

- `Docs/Architecture/Expediente/Exploracion/DIAGNOSTICO-EXPEDIENTE-CREATE-FAILED.md`.
- `Docs/Architecture/Expediente/PROMPT-16-BE-DIAGNOSTICO-ERRORES-CREAR-EXPEDIENTE.md`.
- `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.
- `Tools/jira-open/opsxj.ps1`: lectura del prompt, `Test-PromptReview`, hallazgos, reporte y resolucion de exit code.
- `Tools/jira-open/test-opsxj-prompt-review.ps1` y `Tools/jira-open/package.json`.
- Instrucciones `AGENTS.md` realmente aplicables, plantillas y documentacion del flujo de generacion/revision de prompts. Localizarlas antes de decidir donde integrar la referencia.

El comando `opsxj:test-prompt-review` ejecuta las pruebas internas del revisor; no revisa un documento pasado como argumento. Para un archivo se usa `opsxj.ps1 prompt-review <ruta>`.

## REGLA NORMATIVA A IMPLEMENTAR

Crear una fuente unica en `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md`, o actualizar una equivalente si ya existe y documentar su ubicacion final. Usar identificadores estables para sus requisitos:

| ID | Requisito |
|---|---|
| ERR-01 | Separar codigo publico estable, mensaje de usuario y diagnostico tecnico. En contratos AppResponses<T>, conservar `errors[].Code`, `errors[].UserMessage` y `meta.RequestId`. |
| ERR-02 | Para fallos tecnicos, publicar contexto util y sanitizado en la respuesta HTTP: etapa, operacion, codigo tecnico y detalle disponibles. Usar `meta.Metadata.Stage`, `Operation`, `TechnicalCode` y `TechnicalDetail` como convencion aditiva para contratos compatibles. No inventar informacion desconocida. |
| ERR-03 | Preservar la causa disponible entre repositorio, servicio y frontera HTTP, incluso cuando una capa devuelve un resultado fallido en lugar de lanzar una excepcion. Conservar la cadena interna y distinguir causas principales de fallos secundarios de compensacion. |
| ERR-04 | Sanitizacion antes de truncar. No ex.Message crudo hacia frontend; no exponer SQL, secretos, rutas absolutas, stack traces o datos personales/documentales. Preferir descripciones controladas cuando un mensaje del proveedor no pueda limpiarse con garantias. |
| ERR-05 | Correlacionar respuesta y logs con requestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando este resuelto y sea pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible. |
| ERR-06 | Mantener el diagnostico publico seguro disponible en Production sin depender de stdout, Development ni paginas de excepcion. Debe ser visible en Network; Console requiere comportamiento frontend y no se promete automaticamente. |
| ERR-07 | En APIs existentes, inspeccionar consumidores, serializadores y resolucion de HTTP status; preservar el significado de message y los codigos/estados existentes. No imponer una migracion a almacenamiento u otros contratos que ya ofrecen diagnostico equivalente. |
| ERR-08 | Exigir pruebas de contrato, sanitizacion, propagacion y compatibilidad, ademas de correlacion observable. Una revision textual aprobada no certifica esas pruebas ni demuestra resuelto el incidente original. |

Documentar ejemplo compatible con expediente: `message` conserva `EXPEDIENTE_CREATE_FAILED`, `errors[].UserMessage` conserva el mensaje funcional y Metadata incluye el diagnostico sanitizado. Documentar tambien la excepcion de compatibilidad: si una API ya dispone de diagnostico equivalente en otro campo, evaluar ese contrato y su evidencia sin obligar a duplicarlo o romperlo.

El detalle publico debe ser suficiente para identificar la operacion y clase de fallo, no una copia de la excepcion. El log interno complementa el diagnostico y tambien debe proteger datos sensibles.

## APLICABILIDAD Y HALLAZGOS

Aplicar la nueva regla a prompts que creen APIs o modifiquen explicitamente su contrato/manejo de errores. No activarla solo porque se cite una API de referencia, se mencione almacenamiento, se documente un incidente o se trabaje sobre tooling.

Definir una seccion reconocible de aplicabilidad/contrato de errores y normalizar acentos, mayusculas, saltos de linea y variantes habituales. Combinar contexto de alcance con requisitos expresos; una palabra suelta o una lista de nombres no demuestra cumplimiento.

Emitir hallazgos estables, con severidad, requisito faltante, evidencia y correccion esperada. Propuesta inicial:

| Codigo | Severidad cuando aplica |
|---|---|
| API_ERROR_DIAGNOSTIC_REQUIRED | BLOCKER: falta exigir diagnostico util en la respuesta HTTP. |
| API_ERROR_CAUSE_PRESERVATION_REQUIRED | BLOCKER: no se exige conservar la causa disponible entre capas. |
| API_ERROR_SANITIZATION_REQUIRED | BLOCKER: falta prohibir detalle crudo o exigir sanitizacion. Reutilizar/consolidar hallazgos existentes para no duplicar el mismo incumplimiento. |
| API_ERROR_COMPATIBILITY_REQUIRED | BLOCKER para cambios de contrato existentes sin analisis de compatibilidad. |
| API_ERROR_CORRELATION_REQUIRED | BLOCKER si falta correlacion por RequestId. |
| API_ERROR_PRODUCTION_REQUIRED | MAJOR si no se exige diagnostico seguro independiente del modo de depuracion. |
| API_ERROR_TESTS_REQUIRED | MAJOR si faltan pruebas del contrato de errores y sanitizacion. |
| API_ERROR_SCOPE_REVIEW_REQUIRED | MAJOR cuando el alcance es ambiguo y requiere revision manual; no declarar PASS semantico por inferencia. |

Una excepcion de compatibilidad debe identificar el contrato alternativo y exigir evidencia de equivalencia y pruebas; mencionar "legacy" o "no aplica" sin justificacion no exime los requisitos. Documentar los limites de deteccion: no prometer comprension semantica completa mediante expresiones regulares ni incorporar servicios LLM o red para decidir el resultado.

Preservar el esquema de reporte, rutas, salida de consola y exit codes actuales, salvo ajuste indispensable documentado. No convertir todos los MAJOR en fallos del proceso por esta tarea. No reescribir masivamente reglas preexistentes ajenas al diagnostico de errores.

## CONTEXTO PARA AGENTES

- Enlazar la fuente normativa desde `AGENTS.md` aplicable a esta area y desde las plantillas reales de prompts backend; usar una instruccion breve y accionable, sin copiar la regla completa en varios lugares.
- Verificar el alcance real de descubrimiento de instrucciones: un AGENTS.md del repositorio coordinador no se hereda automaticamente en repositorios hermanos. Documentar cobertura y brechas; actualizar instrucciones satelite solo dentro del alcance y permisos disponibles, sin asumir propagacion automatica.
- Si no existe AGENTS.md pertinente en el coordinador, crear el minimo necesario en la ubicacion cuyo alcance corresponda, preservando cualquier instruccion existente. No modificar skills globales de usuario ni instalar un skill nuevo para esta tarea.
- Actualizar el borrador de revision arquitectonica y las plantillas pertinentes para referenciar los requisitos ERR-01 a ERR-08. Aclarar que las APIs existentes se adaptan al modificar su manejo de errores; no ordenar una migracion general.

## RESTRICCIONES CRITICAS

El codigo ejecutable de esta tarea pertenece a `Tools/jira-open/`. No editar controladores, DTOs, servicios, repositorios ni esquemas de negocio. No publicar, desplegar, crear tickets ni llamar a Jira/GitHub para probar el revisor. Los tests deben usar fixtures locales y temporales aislados.

Mantener las convenciones que los prompts backend ya deben expresar, sin convertirlas en cambios de negocio dentro de este trabajo:

- Controller en `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`, con `[ApiController]`, `[Authorize]` y `AppResponses<T>`. No SQL ni acceso directo a repositories desde controller; delegar a service/use case.
- Conservar el patron ErrorCatalog, ErrorDescriptor y ErrorResponseFactory. Documentar request, response y codigos HTTP mediante Swagger/OpenAPI.
- Repository usa DapperCrudEngine + QueryOptions, consultas parametrizadas y transacciones existentes. Prohibido SQL concatenado. No introducir Entity Framework.

No implementar ahora una utilidad runtime compartida de sanitizacion: puede proponerse como trabajo independiente, con impacto multirrepositorio y pruebas propias. Esta tarea exige su comportamiento en futuros prompts y verifica instrucciones, no provee el componente runtime.

## PRUEBAS OBLIGATORIAS

Ampliar los tests unit/focal del revisor con fixtures de contenido y expectativas de hallazgos, no solo una prueba que replique la expresion regular. Ejecutar el equivalente de build para tooling: validacion de sintaxis PowerShell y pruebas de los comandos modificados.

Matriz minima:

1. Prompt de API nueva conforme: aprobado sin hallazgos nuevos.
2. Prompt de correccion existente con Metadata aditiva y compatibilidad expresa: aprobado.
3. Contrato existente equivalente al de almacenamiento: aprobado con justificacion concreta, sin exigir una migracion.
4. Falta individual de cada requisito: codigo y severidad previstos, sin duplicados innecesarios.
5. Detalle crudo, `ex.ToString()` o dependencia de stdout como unica solucion: no aprobado como cumplimiento de la regla.
6. Prompt que contiene solo nombres de campos/palabras clave, pero no exige el comportamiento: no aprobado como conforme.
7. Prompt de tooling, documentacion o frontend que cita una API sin modificar su manejo de errores: sin falsos bloqueantes de la nueva regla.
8. Variantes con acentos, mayusculas, CRLF/LF y texto equivalente: resultado consistente.
9. Exencion generica "no aplica" frente a alternativa sustentada: distinguirlas.
10. Regresion de reglas anteriores, reportes y exit codes. Validar que los hallazgos siguen siendo accionables.
11. Probar el archivo de expediente PROMPT-16 como referencia de compatibilidad, sin modificarlo silenciosamente para forzar PASS; si incumple la nueva regla, presentar el hallazgo concreto.

Comandos base:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-prompt-review
powershell -NoProfile -ExecutionPolicy Bypass -File Tools/jira-open/opsxj.ps1 prompt-review Docs/Architecture/Expediente/PROMPT-16-BE-DIAGNOSTICO-ERRORES-CREAR-EXPEDIENTE.md
```

Ejecutar pruebas adicionales del flujo de generacion/revision solo si cambian sus integraciones. No se requiere E2E de APIs de negocio: la justificacion es que este cambio valida texto local. Si se amplia el alcance a integracion E2E, explorar primero `e2e:inventory` en `Tools/e2e-agent/` y registrar la evidencia.

## DOCUMENTACION TECNICA

Por ser una actualizacion, ubicar documentacion existente y actualizar documentacion existente del revisor. La carpeta indicada para este trabajo es `Docs/Architecture/Opsxj/Core/`; no pedir nuevamente esa ubicacion. Para un expediente con ticket usar la convencion `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`, reemplazando marcadores por valores reales; no inventar un SCRUM. Solicitar ruta al usuario solo si una ubicacion indispensable no puede deducirse de las instrucciones o del repositorio.

Actualizar o crear en la ubicacion documental confirmada:

- `01-Resumen.md`: problema, alcance y cobertura de instrucciones para agentes.
- `02-Cambios-Tecnicos.md`: funciones, parametros, retorno y errores; deteccion de aplicabilidad, normalizacion y hallazgos.
- `05-Pruebas.md`: matriz, comandos, resultados y limites de validacion textual.
- `05-Contratos-Api.md`: referencia a la regla de errores y ejemplos; aclarar que no se modifica una API runtime en este trabajo.
- `06-Documento-Tecnico-Frontend.md`: impacto esperado de la regla en consumidores, diferencia Network/Console y obligaciones de compatibilidad.
- `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md` y `Diagramas/04-Clases.md`: diagramas Mermaid breves del revisor y sus estructuras, reutilizando los existentes. No inventar clases runtime para representar funciones PowerShell.

Mantener una sola definicion normativa: los demas documentos y las instrucciones de agentes deben enlazarla. Documentar codigos, severidades, aplicabilidad, excepciones justificadas y limites del analisis.

## CRITERIOS DE ACEPTACION

- La regla tiene fuente unica y enlaces verificables desde instrucciones y plantillas aplicables.
- Los prompts de API dentro del alcance reciben hallazgos precisos cuando omiten requisitos.
- Referencias incidentales a APIs no activan indiscriminadamente la nueva regla.
- No se obliga a cambiar `message` ni a romper contratos existentes.
- Los tests demuestran casos positivos, negativos, falsos positivos y regresion.
- El reporte diferencia aprobacion textual, revision manual pendiente y validacion runtime fuera de alcance.
- No se modificaron APIs de negocio ni se realizaron operaciones externas para completar esta tarea.

## ENTREGABLE FINAL

Entregar archivos cambiados, fuente normativa y referencias para agentes, reglas/codigos agregados, evidencia de pruebas y ejemplos de reportes. Explicar limites y alcance efectivo entre repositorios. No afirmar cumplimiento de APIs existentes a partir del resultado de prompt-review.
