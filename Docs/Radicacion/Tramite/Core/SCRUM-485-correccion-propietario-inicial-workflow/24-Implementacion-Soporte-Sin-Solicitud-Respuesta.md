# SCRUM-485: soporte documental sin solicitud de respuesta

Preparación vigente para revisión conjunta: la prueba debe conservar asignado en estado 0 para agregar documentos; pendiente solo cuando se solicite explícitamente. El cierre de 0112 documentado abajo es una ejecución histórica; no deja un fixture disponible para esta revisión. [Corrección del arnés y fixture asignado](25-Punto-Revision-Documental-Sin-Cierre-Automatico.md).


Decisión aprobada e implementada el 2026-11-03, requisitos RQ-20..23 y decisiones D-20..23. Antecedentes: [prueba del soporte](22-E2E-Soporte-Documental-Legacy-0110.md) y [revisión de regresión](23-Revision-Regresion-Politica-Soporte-Sin-Respuesta.md). Los resultados anteriores describen el código ejecutado entonces; no certifican esta corrección.

## Alcance y traspaso técnico

Repositorios modificados: MiApp.Repository y MiApp.Services; pruebas, arnés E2E y documentación en DocuArchiCore. DocuArchi.Api y React conservan rutas, DTOs, serialización y códigos HTTP. Las tareas locales 24.1..24.8 del cambio OpenSpec describen esta ampliación; no se afirma creación de subtareas Jira.

El traspaso a los repositorios hermanos aplica [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md) y [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). ERR aplica al diagnóstico de un contrato existente; no se ordena una migración general de APIs. Evidencia por requisito: `openspec/changes/scrum-485-radicacion-coreecion-propietario-workflo/architecture-review.json.apiErrorReview`.

## Regla implementada

| Configuración backend | Q06 solicitud / Q07 auditoría de solicitud | Preparación de plantilla |
|---|---|---|
| `util_tipo_modulo_envio=3`, cualquier `requiere_respuesta` | Se omiten ambas escrituras | `RAD_GESTION.Flag_Flow=7` dentro de la transacción DA |
| Modalidad distinta de 3 | Conserva la condición anterior `requiere_respuesta=1` | Conserva comportamiento anterior |
| Modalidad backend ausente/inválida y request 3 | No se interpreta como soporte backend confirmado: conserva respuesta y respaldo anteriores | Conserva marcador anterior 2 |

No se modifica `requiere_respuesta`, `activo_modulo_respuesta` ni otro campo de configuración. Q08, estado de Radicación, y Q09, registro PQR, conservan sus reglas. El modo 3 no crea tareas Workflow. No se eliminan ni reparan solicitudes históricas.

## Funciones y motivo

| Repositorio / archivo relativo | Función exacta | Cambio y motivo |
|---|---|---|
| MiApp.Repository / `Repositorio/Radicador/Tramite/RegistroRadicacionPolicyService.cs` | `RegistroRadicacionPolicyService.Evaluate` | Excluye Q06/Q07 exclusivamente por modalidad backend 3. Mantiene firma pública y agrega XML al contrato y a su implementación. |
| MiApp.Repository / `Repositorio/Radicador/Tramite/RegistrarRadicacionEntranteRepository.cs` | `RegistrarRadicacionEntranteConDiagnosticoAsync` | Transmite el valor backend íntegro mediante `ExtraParametros["TipoModuloEnvioBackend"]`; lo distingue del valor con respaldo en request. |
| MiApp.Repository / `Repositorio/Radicador/Tramite/ValoresInternosAltaRadicacion.cs` | `ObtenerMarcadorInicialPlantilla` | Devuelve 7 solo para soporte backend confirmado. El insert de plantilla se confirma junto con las demás escrituras DA o revierte con ellas. No se necesita actualización posterior ni tarea ficticia. |
| MiApp.Services / `Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs` | `RegistrarRadicacionEntranteAsync` / `RegistrarAdvertenciaRespuestaOmitidaEnSoporte` | Advierte cuando modo 3 y respuesta configurada 1. No transforma el aviso en rechazo ni altera la respuesta de éxito. |

El aviso usa el logger existente y código `RADICACION_SOPORTE_RESPUESTA_OMITIDA`, RequestId de la petición, Stage, Operation, DurationMs medido y solo identificadores técnicos permitidos. No contiene nombres, asunto, documentos, SQL, credenciales ni excepción cruda. Un fallo exclusivo del logger se conserva internamente en HttpContext.Items cuando existe contexto y no impide persistir; los fallos de persistencia mantienen su tratamiento original.

## Comprobaciones y límites

Antes de aplicar la corrección, cuatro comprobaciones de política/marcador fallaron y veinte pasaron. Después: compilación sin errores, con advertencias existentes; 234 pruebas focales aprobadas y cinco omisiones por entorno, más 22 pruebas MySQL local aprobadas, sin Docker. El host real `ActualApiProgram_ResolvesCloseGraphAndPublishesCanonicalOpenApi` que fallaba por Azure pasó tras restaurar los assets existentes, sin cambiar paquetes. Las cinco omisiones son pruebas Docker o perfiles de integración no habilitados; se enumeran en la evidencia, no se cuentan como aprobadas.

Las pruebas MySQL usan esquemas efímeros propios, comprueban módulos 1/2/3, respuesta activa/inactiva, respaldo de request, ausencia física de tablas de respuesta para soporte, carrera entre dos altas y reversión de plantilla/consecutivo/registros ante fallo Q08. Las pruebas positivas de Q07 y su fallo permanecen en modalidad 2; no se eliminaron para acomodar la nueva regla.

La E2E creó el radicado **2600456700112**, documento **1005**, estado DA **286**, sin tarea Workflow. Comparó las ocho agrupaciones de tablas con legacy **2600456700110**: 21 comprobaciones de alta/pendiente/toma pasaron. El recorrido se detuvo ante HTTP 503 `RADICACION_COMPLETION_POLICY_DISABLED`; ese primer resultado se conserva íntegro y no se presenta como una ejecución completamente exitosa.

Se continuó sobre **el mismo registro**, sin otro POST de alta, con `FeatureFlags__RADICACION_TERMINATION_POLICY=true` solo en el proceso temporal Production. Política, cierre y reintento idempotente devolvieron HTTP 200 y pasaron seis comprobaciones adicionales. Estado final **2**, plantilla **7**, cero solicitud/auditoría de solicitud y cero vínculo/tarea Workflow. La verificación independiente de ocho agrupaciones de tablas confirmó que la referencia histórica quedó intacta. No se cambió la configuración persistida.

Antes de esa continuación se corrigió una omisión de creación de carpeta temporal en el arnés, previa a cualquier llamada de API en esos intentos. No fue fallo funcional del alta ni causó nuevas escrituras de negocio. Los resultados definitivos se distinguen de ese diagnóstico instrumental.

La comparación conserva las diferencias esperadas de identificadores, instante operativo, estado de referencia pendiente y datos de entrada TipoRadicado/PLACA ya declarados. La diferencia literal de `id_tipo_flujo_workflow` 0 en legacy y NULL en moderno se verificó sin cambio adicional. La eliminación de solicitud y auditoría **es una diferencia intencional** de la regla aprobada, no una paridad de conteos con el comportamiento defectuoso anterior.

La revisión local final cubre **17 archivos, 380 símbolos, cuatro diagramas y siete casos**. LEG revisa **63 miembros** con hashes vigentes, incluidos el helper español nuevo y las dos excepciones justificadas de compatibilidad de Evaluate. ERR-01..08 enlaza código, pruebas HTTP Production, propagación/sanitización/correlación y resultados ejecutados en architecture-review.json. No se añadieron tareas a CI.

Quedan fuera de la aceptación integral la matriz de otros trámites, SCRUM-487 de terminación Workflow y publicación/revisión conjunta del SCRUM. Las ocho tareas 24.1..24.8 corresponden a esta ampliación; completar estas tareas no resuelve los cinco pendientes globales anteriores.

## Evidencias y comandos reproducibles

| Evidencia | Resultado y alcance |
|---|---|
| [Verificación de implementación](Evidencias/implementacion-soporte-sin-respuesta-2026-11-03.json) | Fuentes/binarios, hashes, compilación, 234 focales y 22 MySQL, cinco omisiones explícitas, revisión ERR y límites |
| [Alta y comparación real](Evidencias/e2e-soporte-sin-respuesta-alta-2026-11-03.json) | Nuevo 0112 comparado con legacy 0110, 21 comprobaciones y bloqueo inicial por bandera |
| [Continuación del mismo radicado](Evidencias/e2e-soporte-sin-respuesta-ciclo-2026-11-03.json) | Seis comprobaciones, política/cierre/replay 200, estado final 2 |
| [Referencia preservada](Evidencias/contraste-soporte-sin-respuesta-2026-11-03.json) | Lectura posterior de ocho grupos, hashes coincidentes y diferencia literal revisada |
| [LEG vigente](Evidencias/legibilidad-soporte-sin-respuesta-2026-11-03.json) | 63 miembros contrastados con código actual |
| [DOC local vigente](Evidencias/validacion-documental-soporte-sin-respuesta-2026-11-03.json) | 380 símbolos / cuatro diagramas / siete casos; correspondencia estructural, no prueba conductual exhaustiva |

Desde la raíz de DocuArchiCore:

```powershell
dotnet build tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore -v:q
node .tmp/scrum485-soporte-implementacion/ejecutar-mysql.cjs
node Tools/e2e-agent/run-scrum485-support-policy.cjs --live --current-test-db
node Tools/e2e-agent/run-scrum485-support-lifecycle.cjs --live --current-test-db --registration-report <reporte-local-de-la-alta-propia>
powershell -NoProfile -ExecutionPolicy Bypass -File Tools/jira-open/documentation-local-command.ps1 -ConfigPath Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/documentation-local.json -ReportPath .tmp/scrum485-soporte-implementacion/doc-final.json -Refresh
```

La E2E realiza escrituras reales y retiene su fixture. El arnés de continuación solo admite un reporte de alta propia verificado y no duplica la radicación. Los esquemas MySQL de pruebas de integración sí son efímeros y se eliminan al finalizar. Los arneses ejecutados y el filtro exacto de las pruebas focales se conservan en Evidencias. Los reportes privados de entrada y logs completos permanecen en .tmp, sin incluirlos en documentación pública.

