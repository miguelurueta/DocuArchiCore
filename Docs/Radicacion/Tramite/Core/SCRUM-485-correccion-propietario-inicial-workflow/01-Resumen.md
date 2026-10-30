# SCRUM-485 — Propietario inicial Workflow de Radicación

La preparación de una tarea nueva tomaba `Relacion_Workflow` del destinatario. Ahora utiliza la estructura del actor Gestión ya consultada, exige una identidad Workflow única por `Relacion_Gestion`, contrasta ambas relaciones y comprueba cuenta, grupo, actividad y ruta antes de persistir. El destinatario conserva su responsabilidad de respuesta y el radicador conserva su relación con el actor.

| Responsabilidad | Antes | Después |
|---|---|---|
| Propietario y actividad inicial Workflow | Destinatario y su grupo | Actor autenticado y su grupo validado |
| Destinatario de gestión/respuesta | Destinatario del request canónico | Se conserva |
| Radicador | Relación del actor Gestión | Se conserva |
| Usuario específico del flujo | Configuración de inicio | Se conserva si es cero o compatible; otro propietario se rechaza |

La corrección afecta nuevas altas del endpoint existente. Mantiene módulo 3, tareas reutilizadas, INSERT parametrizado, selección, marcadores y transacciones actuales. No repara tareas históricas ni implementa envío o terminación.

## Antecedentes

Especificación de origen: [BE-12](../../../../Architecture/Radicacion/Core/PROMPT-12-BE-CORRECCION-PROPIETARIO-INICIAL-TAREA-WORKFLOW.md). Contexto histórico: [SCRUM-92](../../SCRUM-92-Integracion-Backend.md), [SCRUM-93](../../SCRUM-93-Integracion-Backend.md), [SCRUM-95](../../SCRUM-95-Integracion-Backend.md), [SCRUM-98](../../SCRUM-98-Integracion-Backend.md) y [SCRUM-329](../../../../Architecture/Radicacion/Core/BE-06-fuente-tipo-modulo-envio-radicacion/01-Resumen.md). Contratos posteriores: [SCRUM-417](../../../Terminar/Core/SCRUM-417-gateway-politica-workflow/01-Resumen.md), [SCRUM-418](../../../../Workflow/Terminar/Core/SCRUM-418-terminar-tarea-completar-gestion/01-Resumen.md) y [SCRUM-421](../../../../Workflow/Terminar/Core/SCRUM-421-unificar-resolucion-ruta-flujo/). No se cambian sus controles de propietario.

## Alcance de la validación local

`documentation-local.json` enumera tres archivos productivos modificados: servicio de alta, catálogo/factory focal y repositorio de grupo. Se inventarían todos sus símbolos, incluidos miembros históricos intactos. La API, DTOs, modelos, autenticación, resolvedor canónico y frontend son contexto referenciado y se contrastan además mediante código y pruebas; no se declara inventario estructural de esos repos completos. Los diagramas representan la preparación afectada y sus llamadas dentro del alcance, sin clasificar clases fuera del alcance como actores ficticios.

La prueba documental acredita correspondencia estructural dentro del alcance; no demuestra cobertura completa del negocio ni sustituye E2E. El estado de ejecución figura en [07-Pruebas.md](07-Pruebas.md).
