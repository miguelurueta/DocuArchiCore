# Refinamiento SCRUM-498

Autoridad: ticket Jira y prompt aprobado Docs/Architecture/Almacenamiento/PROMPT-Corregir-Anexos-Respuesta-Estado-Inicial.md. Continuación solicitada por el usuario.

## D-01 — Permitir estado inicial 0

Un padre existente con ID positivo admite estado 0 con aprobación null, 0 o positiva. Cambiar únicamente el límite <= 0 a < 0.

## D-02 — Compatibilidad de la matriz

Mantener estados positivos y null; rechazar padre inexistente, ID no positivo, estado negativo y aprobación negativa. No bautizar estados negativos como anulación sin evidencia.

## D-03 — Detalle y firma compatible

Conservar IStorageAnexoRespuestaValidator.ValidateParent y documentar su excepción de nombre por contrato. Renombrar solo el auxiliar privado a DescribirRestriccionDelPadre, con XML útil; detalle controlado que no llame inactivo al estado 0.

## D-04 — Transacción intacta

Conservar StorageTransactionCoordinator, el bloqueo FOR UPDATE, la conexión y transacción, la validación de esquema, duplicados, FK, inserción única y commit/rollback. La ampliación autorizada en fase 7 incorpora el diagnóstico del coordinador y repositorio.

## D-05 — HTTP y diagnóstico

Caracterizar respuesta serializada y correlación Production; catálogo de anexos declara 404/409 pero el controlador usa el catálogo genérico y devuelve fallback 500. Registrar H-01 sin repararlo ni crear otro ticket. Reutilizar contrato alternativo actual: meta.RequestId, errors[].Code/UserMessage y message sanitizado.

## D-06 — E2E reales propias

Reutilizar auth/HTTP/upload/flowRunner y arranque Production existentes. Ejecutar init/chunks/status/complete/POST con cinco fixtures aislados; comprobar MySQL, archivo físico y rollback antes de limpiar únicamente recursos propios. Docker no es prerrequisito.

## D-07 — Protección del incidente

No cargar el PDF original, invocar su POST ni escribir sobre respuesta 758, tarea 1124 o radicado 2600456700139. No deducir HTTP histórico de observaciones estáticas.

## D-08 — Documentación propia

Aplicar DOC/LEG/ERR con fuentes y hashes vigentes. Mantener antecedentes SCRUM-250/330, su historial y enlaces a la carpeta técnica SCRUM-498; no sumar nuevas tareas CI.

## D-09 — Entrega por impacto real

Repository y Services requieren implementación por D-11. Core contiene pruebas, arnés, documentos y evidencia. Secuencia Repository → Services → Core. API, Models, DTOs y Abstractions aportan contexto.

## D-11 — Corrección de diagnóstico autorizada

El usuario autorizó ampliar SCRUM-498 tras los hallazgos ERR de fase 7. Repository conserva la causa del resultado fallido y Services emite código y detalle técnico controlados. El fallo de rollback o compensación se señala por separado. Los eventos incluyen requestId, etapa, operación, código, estado, duración y usuario cuando está resuelto. H-01 conserva el fallback HTTP observado.

## D-10 — Entrega local y aprobación

Activar checkpoints development/final en checkouts principales. Publicación solo después de pruebas focales, cinco E2E reales y revisión vigente. No afirmar validación con skips, mocks o compilación; los merges requieren autorización correspondiente.

## Matriz funcional

| Estado respuesta | Aprobación | Resultado con ID positivo y padre existente |
|---|---|---|
| 0 | null / 0 / positiva | Permitido: corrección autorizada |
| null / positiva | null / 0 / positiva | Permitido: compatibilidad existente |
| negativa | cualquiera | Rechazo existente |
| null / 0 / positiva | negativa | Rechazo independiente existente |

Padre inexistente conserva NOT_FOUND; ID no positivo conserva INACTIVE en ValidateParent y validación de payload previa.

## H-01 — Status HTTP existente

StorageAnexoRespuestaErrorFactory.ResolveHttpStatus no es la resolución usada por AlmacenamientoDocumentalController.ToErrorActionResult. Este llama StorageErrorResponseFactory.ResolveHttpStatus y emplea 500 para códigos de anexos desconocidos. Confirmar por pruebas HTTP y E2E; no atribuir status observado en fixtures al incidente original.

## Fuentes inspeccionadas

- Services: validador completo, consumidor StorageTransactionCoordinator.TryInsertAnexoRespuestaAsync, AlmacenarDocumentoUseCase y catálogos/fábricas.
- Repository: ValidateRespuestaRadicadoAsync bloquea con FOR UPDATE en la misma transacción e inserta la relación existente.
- Legado: Button_anexo_cargar_Click; rama SUBE_ANEXO; upload_subir_anexo_a_la_respuesta y Registra_anexo_respuesta completos. Se comprueba existencia/responsable y se registra el anexo sin exigir estado positivo ni formalización; comparación estática, no certifica ejecución legacy.
- Pruebas: StorageAnexoRespuestaValidatorTests y StorageTransactionCoordinatorAnexoRespuestaTests usan 0 como rechazo; deben preservar controles negativos usando valores negativos.
- E2E: gestionRespuestaAnexoCorrespo.live.e2e.test.js usa una configuración/fixture existentes que no se ejecutarán sobre datos compartidos; se reutilizará su recorrido con inputs propios.

## Normas

- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md
- Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md
- Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md
