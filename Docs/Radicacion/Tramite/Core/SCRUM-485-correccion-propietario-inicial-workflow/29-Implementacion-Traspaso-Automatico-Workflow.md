# Traspaso automático de Radicación a Workflow — RQ-26

Implementación aprobada dentro de SCRUM-485. Antecedente: [28 — revisión previa](28-Revision-Regresion-Continuidad-Workflow-Modalidad1.md). No reemplaza las evidencias históricas ni los pendientes de otros requisitos.

## Alcance implementado

El POST existente `POST /api/radicacion/registrar-entrante?tipoModuloRadicacion=1` consulta la configuración backend del trámite. Para `util_tipo_modulo_envio=1`, prepara identidad Workflow del actor autenticado, grupo, actividad, ruta, gabinete y nodo inicial cuando hay flujo. Conserva la validación previa del expediente relacionado y la política de respuesta.

Después de confirmar el alta DA ejecuta una fase automática adicional: crea o recupera una tarea Workflow, vincula la solicitud de respuesta cuando corresponde y confirma el marcador de plantilla. **No crea registros en `ra_rad_estados_modulo_radicacion` para esta modalidad.** No se añadió endpoint, worker, cola, tabla ni dependencia de infraestructura.

| Configuración backend | Estado DA nuevo | Marcador inicial Workflow | Selección inicial | Marcador plantilla |
|---|---|---|---|---|
| Modalidad1: continuar en Workflow | Ninguno | 0 | NULL | 4 durante traspaso; 1 confirmado |
| Modalidad2: continuar en Radicación | 0, asignado | 1 | Fecha operativa | 2 antes del vínculo; 7 confirmado |
| Modalidad3: soporte documental | 0, asignado | No aplica: sin tarea | No aplica | 7 |

`TipoDocEntrante.flow_tipo` no se actualiza. El marcador de `ra_registro_general_radicacion` permanece en cero. La reserva4 impide presentar las nuevas altas a la selección `Flag_Flow=0` del enlace externo inspeccionado; su ejecución efectiva no fue observada. No se migraron registros históricos.

## Funciones y repositorios

Rutas relativas a cada repositorio. [Inventario completo con firmas](04-Funciones.md), [secuencia con parámetros y retornos](Diagramas/02-Secuencia.md), caso UC-09 en [modelo de requerimientos](02-Modelo-De-Requerimientos.md).

| Repositorio / archivo | Función | Cambio y propósito |
|---|---|---|
| MiApp.Services / `Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs` | `RegistrarRadicacionEntranteAsync`, `RequierePreparacionWorkflow`, `ValidarPreRegistroWorkflowAsync`, `ValidarGrupoActividadYRutaDelActorAsync` | Prepara modalidades1/2 y rechaza contexto incompatible antes de persistir; solo1 exige coincidencia con ruta configurada del trámite. La creación inmediata y el vínculo DA anteriores siguen exclusivos de2. |
| Mismo archivo | `RegistrarTareaWorkflowInternaAsync` | Envía propietario/actividad ya validados, consecutivo/fecha definitivos y nodo de flujo separado de actividad; usa capacidad sin selección solo1. |
| MiApp.Services / `Service/Radicacion/Tramite/TraspasoAutomaticoWorkflowService.cs` | `ConfirmarContinuidadModalidadWorkflowAsync`, `CrearFalloTraspasoAutomaticoWorkflow` | Coordina fase posterior al alta, agrega identidad WF al éxito y conserva identidad DA ante fallo parcial. |
| MiApp.Repository / `Repositorio/Radicador/Tramite/ValoresInternosAltaRadicacion.cs` | `ObtenerMarcadorInicialPlantilla` | Reserva4 exclusivamente para modalidad1 fijada por backend. Conserva2/3 y fallback previo. |
| MiApp.Repository / `Repositorio/Radicador/PlantillaRadicado/TraspasoAutomaticoWorkflowRadicacion.cs` | `ConfirmarTraspasoAutomaticoWorkflowAsync` | Bloquea documento único, valida propietario/configuración/respuesta y ausencia de estado DA, solicita tarea idempotente, actualiza vínculo y marcador en transacción DA. |
| MiApp.Repository / `Repositorio/Workflow/RutaTrabajo/RegistroRadicadoTareaWorkflowRepository.cs` | `RegistrarTareaWorkflowSinSeleccionAsync`, `RegistrarTareaWorkflowConSeleccionAsync` | Capacidad nueva deja selección NULL/marcador0. Sobrecargas anteriores conservan firma y selección inicial. |
| MiApp.Repository / `Repositorio/Workflow/RutaTrabajo/RegistroWorkflowSinSeleccion.cs` | `BloquearRutaYRecuperarTareaDelRadicadoAsync` | Serializa por ruta; exige mapeo único del consecutivo; detecta ambigüedad y contrasta identidad del primer estado, permitiendo estados posteriores legítimos sin alterarlos. |

Se reutilizan las implementaciones registradas en DI mediante capacidades adicionales y clases parciales. `RaRadEstadosModuloRadicacionR.cs` únicamente recibe la declaración `partial` para esta ampliación. Obligaciones de traspaso a repos hermanos: [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md); evidencias y hashes vigentes en `architecture-review.json`. No hay commit ni publicación de esta ampliación.

## Contrato HTTP y errores

El éxito conserva HTTP200 y `AppResponses<RegistrarRadicacionEntranteResponseDto>`. Para modalidad1, `ReturnRegistraRadicacion.IdEstadoRadicado=0` y `MetadataOperativa` agrega `idTareaWorkflow`, `idRutaWorkflow`, `traspasoWorkflowConfirmado=true`. No se exige un campo nuevo en la petición.

Un fallo posterior al alta devuelve HTTP400, `success=false`, `errors[0].Code=RADICACION_TRASPASO_WORKFLOW_FALLIDO` y mensaje funcional controlado. **`data` conserva el radicado ya creado:** es una diferencia intencional de esta nueva rama parcial, para no inducir otra radicación. `meta.Metadata.AltaRadicacionConfirmada=true`, `Stage`, `Operation`, `TechnicalCode` y `TechnicalDetail` permiten diagnóstico seguro. No confundir HTTP400 con rollback de toda la operación. Los códigos y estados anteriores permanecen vigentes.

Si no se conoce el resultado del commit DA o WF, se comunica `RADICACION_TRASPASO_COMMIT_OUTCOME_UNKNOWN`. El diagnóstico conserva la causa interna disponible y separa errores secundarios; causa ausente o desconocida se declara sin inventarla. Respuesta y log comparten RequestId; el evento incluye operación, etapa, código, estado, duración y actor, sin excepción cruda, SQL, credenciales ni contenido documental.

## Recuperación y límites

DA y Workflow tienen **transacciones separadas**. Un fallo tras confirmar WF puede dejar el documento reservado4 y una tarea existente. Reejecutar **la fase interna sobre la misma identidad documental** recupera esa tarea y confirma el vínculo; no crea otro radicado. Cuatro confirmaciones concurrentes recuperan una sola tarea. El vínculo previo de respuesta no puede apuntar a una tarea distinta.

No se implementó barrido al reiniciar, botón de recuperación ni endpoint manual. Una caída del proceso antes de completar esta fase requiere recuperación operativa; **no repetir el POST de registro**. Esta limitación no se presenta como recuperación automática garantizada.

Quedan fuera carga documental, inventario, actualización de primera imagen, React, toma/terminación Workflow y corrección del vínculo documental de expediente observado en0114. La prueba automática verificó disponibilidad por persistencia inicial. Posteriormente el usuario confirmó manualmente la tarea en el módulo Workflow, según la aceptación siguiente.

## Pruebas y E2E real

Pruebas nuevas: `tests/TramiteDiasVencimiento.Tests/Radicacion/Tramite/TraspasoModalidadWorkflowTests.cs` y `TraspasoWorkflowSqlTests.cs`. Los casos HTTP usan servidor Kestrel Production y dobles de persistencia declarados; la E2E siguiente usa autenticación y repositorios reales. Las pruebas SQL crean y eliminan exclusivamente sus esquemas propios en MySQL local, sin Docker.

La E2E ejecutó **una sola alta** con Luz Gestión141/radicador27/Workflow137, trámite2 SOLICITUD, plantilla67 y ruta9. Resultado: **radicado2600456700115**, documento1008 y **tarea1102**, HTTP200. Verificó21 condiciones: identidad/actividad91, respuesta y auditoría vinculadas, cero estados DA, marcador0, selección NULL, campos dinámicos, marcador plantilla1, un solo incremento de consecutivos y referencia0114 intacta. El radicado queda conservado para revisión conjunta, sin subir archivos ni terminarlo.

Arnés: `node Tools/e2e-agent/run-scrum485-workflow-transfer.cjs --live --current-test-db`. Los resultados públicos sanitizados, hashes de fuentes/binarios y resultados TRX están en `Evidencias`; entradas, respuestas completas y conexiones permanecen fuera de la documentación pública en `.tmp`/configuración privada. No ejecutar de nuevo el arnés para recuperar este radicado: produciría otra alta.

La regresión focal ejecutó237 pruebas correctas y7 omitidas por requisitos de entorno. La ejecución local MySQL separada ejecutó27 correctas sin omisiones, incluyendo tres nuevas de traspaso y las pruebas de expediente con SQL. No sumar ambos contadores como pruebas únicas: sus alcances pueden coincidir. Los resultados finales de compatibilidad HTTP, legibilidad y validación documental se registran por separado en la evidencia vigente.

La validación documental es **solo local**, comprueba cuatro diagramas requeridos, sintaxis Mermaid y correspondencia estructural de500 símbolos/23 archivos y nueve casos de uso declarados. No demuestra por sí sola fidelidad completa del comportamiento ni cobertura integral. Los pendientes globales del SCRUM y escenarios no ejecutados permanecen explícitos; no se garantiza ausencia universal de regresiones.

## Aceptación manual en el módulo Workflow

El usuario confirmó: «tarea comprobada en el mdulo workflow». La confirmación corresponde al caso en revisión: radicado **2600456700115**, tarea **1102**. Complementa la E2E automática con comprobación manual en el módulo Workflow. No acredita carga documental, selección ni terminación de la tarea. Evidencia: [aceptación manual](Evidencias/aceptacion-manual-workflow-tarea-1102.json). Los resultados automáticos anteriores se conservan sin reescribir.
