# SCRUM-485 — Ampliación de correcciones del alta de Radicación

Alcance autorizado el 2026-11-01; implementación actualizada el 2026-11-02. Las ocho correcciones están aplicadas en Services/Repository, con compilación completa y pruebas focales. El nuevo E2E real comparó ocho grupos/171 columnas, con 37 comprobaciones aprobadas y siete diferencias residuales; véase 13-E2E-Real-Comparacion-Legacy.md. La aceptación integral continúa pendiente. Este documento pertenece al mismo SCRUM y complementa [01-Resumen.md](01-Resumen.md).

La [auditoría inicial](11-Auditoria-Regresion-Ampliacion.md) encontró tres regresiones bloqueantes. Se corrigieron antes de aplicar los archivos: modalidad de respaldo, omisión del vínculo nulo en módulo 3 y conservación del AppResponses fallido anterior. Las fuentes finales pasan 153/153 focales y 11/11 MySQL local. Ese resultado no demuestra ausencia universal de regresiones ni completa la aceptación E2E.

Fuentes de ejecución: [proposal.md](../../../../../openspec/changes/scrum-485-radicacion-coreecion-propietario-workflo/proposal.md), [design.md](../../../../../openspec/changes/scrum-485-radicacion-coreecion-propietario-workflo/design.md), [refinement.md](../../../../../openspec/changes/scrum-485-radicacion-coreecion-propietario-workflo/refinement.md), [spec.md](../../../../../openspec/changes/scrum-485-radicacion-coreecion-propietario-workflo/specs/jira-scrum-485/spec.md) y [tasks.md](../../../../../openspec/changes/scrum-485-radicacion-coreecion-propietario-workflo/tasks.md). Ticket: [SCRUM-485](https://contasoftcompany.atlassian.net/browse/SCRUM-485). La modificación local de estos artefactos no acredita sincronización de subtareas en Jira.

## Alcance y autorización

Se agregan ocho correcciones exploradas en la comparación entre el alta moderna 2600456700098 y las altas legacy 2600456700099/2600456700100, además de la revisión de código del control de estado activo. Los registros se usan como referencias de diagnóstico, no como constantes de implementación ni autorización para repararlos.

Implementación prevista: `MiApp.Services` y `MiApp.Repository`. Coordinación, pruebas y documentación: `DocuArchiCore`. `DocuArchi.Api`, DTOs/Models y React se revisan como contexto/consumidores; no se ha demostrado necesidad de otro contrato público, API, esquema o modificación funcional frontend. Si aparece esa necesidad, concretar primero su impacto y actualizar el diseño, sin extenderla silenciosamente.

El alcance original de propietario inicial fue probado, pero sus aserciones E2E no verificaron toda la consistencia de datos. Se conservan sus evidencias como antecedente. La revisión global queda reabierta y la publicación sigue detenida. Esta ampliación no ejecuta cambios de aplicación, modificaciones de base ni nuevas altas.

## Matriz de correcciones

| Decisión / requisito | Evidencia observada | Cambio planificado | Tareas |
|---|---|---|---|
| D-08 / RQ-08 | La consulta de activo y React usan estado 0 por radicador/plantilla; tomar pendiente rechaza otro activo. El POST de alta no hace esa comprobación y Q08 inserta otro estado 0. | Garantía atómica compartida alta/toma para las modalidades que crean estado 0, sin consumo persistido de consecutivo al rechazar. | 11.1..11.4 |
| D-09 / RQ-09 | El RADICADO dinámico del alta moderna quedó vacío. El mapeo se preparó desde el request antes de tener el consecutivo generado. | Completar el valor desde el resultado backend antes de crear los datos de la tarea nueva. | 12.1..12.2 |
| D-10 / RQ-10 | DESTINATARIO de respuesta usa al interno en el moderno y al remitente externo en el legado. TIPO_RESPUESTA_ELAB_USUARIO quedó en 0 frente a 1. | Corregir ambas fuentes y conservar responsable interno/actor separados; indicador desde requiere_respuesta. | 13.1..13.3 |
| D-11 / RQ-11 | Flag_Flow moderno constante 1 en plantilla y general. Para el caso módulo 2 legacy observado: plantilla 7 al quedar vinculada y general 0; el código legacy prepara 2 antes de asignar. | Matriz por etapa/modalidad/consumidor; aplicar el estado de vínculo exitoso solo después de confirmarlo. | 14.1..14.4 |
| D-12 / RQ-12 | Builders DA usan UtcNow y el registro de tarea Workflow usa Now. Existe IDateHelper con retorno tipado local, ajeno hoy al alta. | Una fecha operativa local capturada y pasada por contratos internos a las escrituras del mismo evento. | 15.1..15.3 |
| D-13 / RQ-13 | Endpoint real devuelve 2026-11-02 para base 2026-11-01 y un día; el cálculo legacy y el registro de referencia usan 2026-11-03. No había feriados configurados en el intervalo consultado. | Ajustar la regla de días laborales comprobando límites y consumidores; no sustituir la fecha del POST ni hardcodear el caso. | 16.1..16.3 |
| D-14 / RQ-14 | desc_op vacío y CAMPOS nulo en la auditoría moderna comparada. El builder no incluye el nombre real desc_op ni construye CAMPOS. | Completar operación y campos en el registro de auditoría de dominio con formato y esquema reales. | 17.1..17.3 |
| D-15 / RQ-15 | El E2E original aprobó propietario/actividad/responsable, no la paridad completa. La reproducción de 0100 devolvió HTTP 400 por TipoRadicado 0 y no creó filas nuevas. | Pruebas focales, nuevo E2E comparable y ampliación gradual por configuración; aceptación/revisión nueva. | 18.1..20.5 |

## Rutas de código contrastadas

Las rutas de esta tabla son relativas a la raíz del repositorio indicado. Se documentan fuentes de la exploración, no un inventario completo de todos los métodos de esos módulos. El inventario y diagramas de implementación se ampliarán en 20.1 después de implementar.

| Repo | Ruta | Papel en el hallazgo |
|---|---|---|
| MiApp.Services | Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs | Preparación, invocación de alta, creación y confirmación del vínculo Workflow; no consulta otro activo antes del alta. |
| MiApp.Repository | Repositorio/Radicador/Tramite/RegistrarRadicacionEntranteRepository.cs | Transacción DA, lock de consecutivos y Q03/Q05/Q06/Q07/Q08; Q08 inserta estado inicial. |
| MiApp.Repository | Repositorio/Radicador/Tramite/RadicacionPendienteEstadoActivoRepository.cs | Consulta estado 0 por radicador/plantilla; hasta dos filas para detectar multiplicidad. |
| MiApp.Services | Service/Radicacion/Tramite/RadicacionPendienteEstadoActivoService.cs | Devuelve contexto del activo y advertencia de multiplicidad; no impide por sí mismo el POST de alta. |
| MiApp.Services | Service/Radicacion/Tramite/TomarRadicadoPendienteService.cs | Comprobación previa de otro activo y delegación de toma. |
| MiApp.Repository | Repositorio/Radicador/Tramite/TomarRadicadoPendienteRepository.cs | Consulta de otro activo y cambio condicionado 1 → 0 en operaciones separadas. |
| DocuArchi.Api | Controllers/Radicacion/Tramite/RadicacionPendientesController.cs | GET /api/radicacion/pendientes/estado-activo y operaciones existentes de pendientes. |
| React | src/modules/radicacion/components/RadicacionStartupGuard.tsx | Consulta inicial y restauración de contexto activo. |
| React | src/modules/radicacion/hooks/RadicacionTabs.tsx | Bloqueo visual de nueva Radicación cuando existe contexto activo. |
| MiApp.Services | Service/Radicacion/RelacionCamposRutaWorklflow/AsingacionValoresDatosRadicadoRutaWorklflow.cs | Prepara valores dinámicos desde el request. |
| MiApp.Repository | Repositorio/Workflow/RutaTrabajo/RegistroRadicadoTareaWorkflowRepository.cs | Inserta tarea/estado y datos dinámicos con valores recibidos. |
| MiApp.Repository | Repositorio/Radicador/Tramite/RegistroSolicitudRespuestaBuilder.cs | Fuentes de DESTINATARIO, responsable y campos de respuesta. |
| MiApp.Repository | Repositorio/Radicador/Tramite/RegistroPlantillaBuilder.cs | Marcador y fechas de la tabla de plantilla. |
| MiApp.Repository | Repositorio/Radicador/Tramite/RegistroGeneralBuilder.cs | Marcador inicial del registro general. |
| MiApp.Repository | Repositorio/Radicador/Tramite/RegistroEstadoIniciallBuilder.cs | Estado DA inicial 0 y fecha de registro. |
| MiApp.Repository | Repositorio/Radicador/PlantillaRadicado/RaRadEstadosModuloRadicacionR.cs | Confirmación del vínculo de tarea en DA y respuesta. |
| MiApp.Services | Service/DateHelper/DateHelper.cs | Fecha local tipada disponible; distinguir métodos que ignoran su argumento. |
| MiApp.Services | Service/Radicacion/Tramite/FechaLimiteRespuestaService.cs | Cómputo actual y consulta de días/feriados. |
| MiApp.Repository | Repositorio/Radicador/Tramite/RegistroLogRespuestalBuilder.cs | Construcción de auditoría con candidatos de columna incompletos. |
| Legacy | radicador/Class_ra_rad_estados_modulo_radicacion.vb | Asignación Workflow y actualización del marcador después de asignar. |

Raíces de contexto: React `D:/imagenesda/React/DocuArchiCore.react`; Legacy `D:/imagenesda/DocuachiNet/DocuArchiNet`. El legado es solo lectura. Otros archivos de fecha/registro legacy ya revisados deben quedar identificados por símbolo/ruta exactos en las tareas 14.1/16.1/17.2; esta tabla no sustituye esa trazabilidad.

## Reglas que se conservan

- `TipoRadicado` es un dato válido del sistema nuevo y debe guardarse. No habilitar cero por imitar un campo no utilizado por el legado; para la prueba positiva se reutilizó INTERNA (2) del fixture moderno 0098, sin atribuir al usuario esa elección.
- Conservar `FECHA_SELECCION` inicial moderna, la separación actor/radicador/destinatario y el propietario del actor autenticado.
- La regla de un activo es por radicador y plantilla en su alias; no bloquear por registros de otros usuarios ni confundir usuario Gestión con usuario radicador.
- `estado` de DA, `Flag_Flow` de plantilla/general, `ESTADO_TAREA`, `ESTADO_ACTIVIDA_MODULO_RAD` y el campo dinámico `estado_modulo_radicado` tienen significados diferentes.
- No reescribir datos históricos ni aplicar constantes obtenidas de los registros de diagnóstico.
- No convertir todas las modalidades a módulo 2. Respetar la configuración backend y las ramas que realmente crea el alta.
- Conservar límites de transacción DA/WF y reutilización de tareas; no declarar una atomicidad distribuida inexistente.

## Fuera del alcance de esta ampliación

- [BE-13: normalización al tomar pendientes](../../../../Architecture/Radicacion/Core/PROMPT-13-BE-NORMALIZAR-SELECCION-WORKFLOW-AL-TOMAR-PENDIENTE.md).
- [Prompt 18: terminación manual inicial desde Radicación](../../../../Architecture/Workflow/Terminar/Prompt/BackEnd/18-corregir-envio-inicial-radicacion-terminacion-manual.md), incluidos retiro de rechazos por marcador y DA 0 → 2.
- Cambios preventivos en bandejas Workflow/Gestión de Respuesta, reparación de radicados existentes o modificación masiva de tipo_doc_entrante.
- Las demás configuraciones de trámites no se declaran corregidas ni cubiertas hasta ejecutar su caso. La revisión previa encontró 63 tipos con tipo_tramite 1, incluyendo inactivos, salientes y variantes que no corresponden a este endpoint normal entrante.

## Secuencia de aceptación

1. Definir mecanismo de exclusión y matriz de marcadores contra el esquema/código reales.
2. Implementar las correcciones con pruebas focales de comportamiento, persistencia y concurrencia, sin duplicar mecanismos existentes.
3. Verificar HTTP Production, errores afectados y regresiones de propietario, selección y TipoRadicado.
4. Retomar el E2E en las bases DA/WF actuales del equipo, sin Docker. Preparar entradas equivalentes al caso legacy, declarando la diferencia intencional de TipoRadicado. No inventar PLACA, fechas u otros valores para saltar validación.
5. Comparar plantilla, registro general, estado DA, respuesta, auditoría, tarea, estado Workflow y datos dinámicos. Distinguir IDs/horas de creación necesariamente diferentes de incoherencias de campo o fuente.
6. Comprobar que otro POST queda bloqueado mientras hay estado 0 y se habilita después de dejar el radicado propio de prueba en pendiente 1. No depender de la terminación aún pendiente del Prompt 18.
7. Continuar con el usuario la matriz por configuración. Identificar cada caso aprobado/fallido/pendiente y su entrada real; no declarar cobertura completa por un caso exitoso.
8. Actualizar documentación/inventario/diagramas contra la implementación final y renovar revisión local DOC/LEG/ERR y reconstrucción antes de reanudar publicación.

## Aplicabilidad / contrato de errores

Tipo: API existente. Se conservan POST /api/radicacion/registrar-entrante, GET de estado activo y operaciones de pendientes/cálculo existentes. Los nuevos rechazos por activo y los fallos afectados de preparación/persistencia aplican [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md). Revisar consumidores, serializadores y resolución HTTP antes de implementar; preservar message, códigos/estados existentes y payload exitoso donde no se cambien expresamente.

Reutilizar catálogos, factorías y DatabaseOperationDiagnostics existentes. Separar código público estable, mensaje funcional y diagnóstico controlado de etapa/operación/código técnico/detalle disponible; no inventar la causa desconocida. Conservar cadena causal y fallos secundarios de rollback sin sustituir el motivo principal. Sanitizar antes de truncar y no exponer SQL, rutas, excepción cruda, secretos ni datos documentales/personales. Correlacionar RequestId de respuesta/log con stage, operation, errorCode, metaStatus, durationMs y usuario resuelto, sin volcar CAMPOS del registro de dominio en el log técnico.

Ejecutar pruebas HTTP serializadas en Production para causa conocida/desconocida, resultado fallido sin excepción, compatibilidad, sanitización y correlación observable. Registrar evidencia por ERR-01..08 en architecture-review.json.apiErrorReview con código/prueba/resultado y hashes finales. Un PASS textual, una compilación o la evidencia original no acredita la ampliación.

Aplicar [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) a miembros nuevos/modificados y [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) al cierre local. Incluir estas normas y [AGENTS.md](../../../../../AGENTS.md) explícitamente en traspasos a hermanos; no se heredan allí. No añadir trabajo remoto a CI para la validación documental.

## Evidencia y límites

- [ampliacion-alta-2026-11-01.json](Evidencias/ampliacion-alta-2026-11-01.json): observaciones seleccionadas y procedencia de la exploración; no contiene payloads personales ni acredita una prueba positiva nueva.
- [architecture-review-alcance-original-2026-11-01.json](Evidencias/architecture-review-alcance-original-2026-11-01.json): revisión anterior preservada como antecedente del propietario inicial.
- [e2e-base-local-actual.json](Evidencias/e2e-base-local-actual.json): E2E original, con alcance limitado a sus aserciones. No se sobrescribe ni se presenta como aceptación de los ocho cambios nuevos.

Los detalles de comparación y la reproducción fallida se conservan localmente en `.tmp/comparacion-radicados-0098-0099/` y `.tmp/comparacion-radicado-0100/`. Son artefactos locales de exploración, no enlaces de entrega remota ni evidencia autosuficiente sin los resúmenes sanitizados persistidos. No se capturó el JWT/binario del alta legacy original y no se afirma esa procedencia. La reproducción moderna equivalente fue HTTP 400 por clasificación cero, sin nuevas filas; no se presenta como alta E2E exitosa.

## Ampliación implementada — 2026-11-02

Las correcciones de las filas D-08..D-14 están aplicadas y probadas focalmente; los puntos de aceptación contra las tablas de negocio permanecen abiertos en tasks.md. La procedencia y resultados finales están en Evidencias/verificacion-fuentes-finales-2026-11-02.json. Los HEAD indicados son las bases de los cambios locales, no commits nuevos que ya contengan la ampliación.

Rectificación sobre PLACA, 2026-11-02: el usuario aclaró que este campo no está relacionado con interna/externa ni debe condicionarse a esa distinción. La lectura histórica de indicadores de metadata se conserva como dato observado, pero mi interpretación funcional fue incorrecta. No demuestra un defecto de modalidad. DetallePlantillaRadicadoR.SolicitaCamposDnamicos consulta los campos por plantilla y ValidaCamposObligatoriosService revisa Campo_Obligatorio y Estado_Campo; el recorrido inspeccionado trata PLACA como cualquier campo dinámico.

Se retira el hallazgo PLACA_MODALITY_VALIDATION_MISMATCH y el bloqueo de E2E deducido de esa asociación. No se propone filtrar PLACA por modalidad ni cambiar código o metadata por ese motivo. La tarea 18.3 queda enfocada en verificar la configuración efectiva y los datos de este campo dinámico para la entrada comparable, sin inferir reglas por su nombre ni inventar valores. TipoRadicado moderno se prepara por su propio contrato, de forma independiente. Las entradas y tareas históricas 0098/0099/0100 permanecen sin reparación.
