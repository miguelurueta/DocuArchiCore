## Why

Restricción posterior vigente: React solo lectura y prompts de traspaso por instrucción del usuario2026-11-05. La implementación continúa en backend y su aceptación por API real; no se declara completada la interfaz ni se ejecutan cambios frontend en esta retoma.

Ampliación aprobada 2026-11-05, D-28/RQ-28: corregir modalidad documental inferida desde relaciones sin mezclarla con Interna/Externa. Nuevo1 sin vínculos, Anexo2 con expediente y Relacionado3 con radicados, también cuando coexiste expediente, conservando ambos. Incorporar tareas backend/React30.1..30.16 y prompt de traspaso para eliminar casillas manuales y mostrar modalidad calculada. La revisión previa del consumidor React se amplía únicamente para este comportamiento; no implica implementación ejecutada, reparación histórica ni aprobación de publicación. Detalle y límites en [documento35](../../../Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/35-Politica-Nuevo-Anexo-Relacionado.md).

El alcance original corrigió la preparación del propietario inicial Workflow desde el actor autenticado, conservando al destinatario responsable. La comparación posterior del alta moderna con radicados legacy encontró además inconsistencias de datos y ausencia de control de otro radicado activo en el POST. El 2026-11-01 el usuario autorizó incorporarlas a este mismo SCRUM y retomar el E2E después de corregirlas. La aceptación original se conserva como antecedente; no acredita esta ampliación ni autoriza reparar filas históricas.

## What Changes

- Actualización autorizada el 2026-11-03: convertir en tareas e implementar soporte documental de modalidad backend 3 sin solicitud ni auditoría de respuesta, con advertencia técnica segura y marcador de plantilla 7 confirmado dentro de la transacción DA. Conservar otras modalidades, contratos y registros previos; ejecutar regresión y E2E real con oráculo de negocio, sin exigir al nuevo registro las solicitudes indebidas del legado.

- Retoma posterior autorizada con «continua»: corregir la fecha completa de HORA_REGISTRO consumida por los listados legacy y reforzar el oráculo de la E2E; formalizar la dependencia del marcador inicial con Prompt 18, sin aplicar una modificación parcial que bloquee el envío.

- Resolver la identidad única del actor usando la consulta canónica de autorización y contrastar su relación de Gestión.
- Validar cuenta, grupo, actividad, ruta y propietario específico de flujo antes del alta.
- Mantener separados radicador, propietario inicial y destinatario responsable de respuesta; preservar módulo 3 y tareas existentes.
- Añadir diagnóstico compatible, pruebas focales, HTTP Production, persistencia aislada y escenario E2E; documentar bloqueos reales.
- Impedir otro estado activo por radicador y plantilla, coordinando alta y toma de pendientes frente a concurrencia.
- Completar el consecutivo generado en datos dinámicos Workflow y corregir destinatario externo, indicador de respuesta, marcadores de alta, fechas operativas y auditoría.
- Resolver la diferencia de cálculo de vencimiento observada entre el servicio actual y el legado, sin reemplazar arbitrariamente la fecha enviada en el formulario.
- Ejecutar, después de las correcciones y pruebas focales, un nuevo E2E comparativo sobre las bases actuales del equipo y ampliar la matriz de configuraciones junto con el usuario.
- Conservar TipoRadicado válido, propietario del actor y selección inicial moderna; mantener BE-13 y Prompt 18 en sus alcances separados.

## Capabilities

### New Capabilities
- jira-scrum-485: Alta de Radicación con propietario inicial del actor, datos coherentes y control de activo único.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-485
- OpenSpec change path: openspec/changes/scrum-485-radicacion-coreecion-propietario-workflo/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Contexto multi-repo: openspec/context/multi-repo-context.md.
- Implementación ampliada: MiApp.Services y MiApp.Repository en los archivos delimitados por D-08..D-15. DocuArchi.Api y React se revisan como consumidores/frontera HTTP, sin diff funcional previsto; DTOs/Models siguen como consulta. Sin nueva API, nuevo DTO público, migración de esquema ni transacción distribuida.
- Documentación propia: Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/.
- Legibilidad de metodos: Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08).
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Ampliación y evidencia de exploración: Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/10-Ampliacion-Correcciones-Alta-Radicacion.md. Revisión global reabierta; publicación detenida hasta completar las tareas nuevas y su aceptación.


Ampliación autorizada 2026-11-03: registrar e implementar la obligatoriedad del expediente relacionado desde tipo_doc_entrante.obliga_exp_radicado y validar cualquier expediente informado. Conservar contrato HTTP existente, expediente opcional ausente, modos de envío y fixtures previos.

Ampliación de planificación solicitada por el usuario: D-27/RQ-27, completar radicación relacionada con uno o varios radicados existentes mediante Q04 del POST actual. Registrar tareas29.1..29.15 para implementar después y exigir E2E real, incluyendo comparación con un caso relacionado del legado. Alcance futuro: MiApp.Services/MiApp.Repository y pruebas/documentación del coordinador; DTO/API/React como contratos y consumidores a inspeccionar, sin autorizar ahora cambios de código ni otra alta. Diferenciar relacionado3, anexo2, interna/externa y util_tipo_modulo_envio; preservar expediente y continuidad ya aceptados. Plan: Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/30-Plan-Radicacion-Relacionada-Y-E2E-Real.md. No declarar la ampliación implementada ni cubierta por las E2E previas.
