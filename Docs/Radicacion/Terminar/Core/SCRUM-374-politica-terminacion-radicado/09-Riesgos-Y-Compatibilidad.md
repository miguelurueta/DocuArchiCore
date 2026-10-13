# Riesgos, compatibilidad y activación

## Riesgos controlados

| Riesgo | Control |
|---|---|
| Activación sin módulos Workflow | Feature apagada; adaptador sin capacidad y fallo cerrado. |
| Ejecución del legacy dinámico | No hay referencia de runtime al código legacy. |
| Suplantación o acceso cruzado | Validación de claims y relación usuario gestión–usuario radicador. |
| Configuración ambigua | Conflicto HTTP 409 y ausencia de acción. |
| Efecto accidental de una lectura | Repositorio sin métodos de escritura; tests verifican que Workflow no se invoca en rutas cerradas. |

## Criterios de activación

1. Prompts 01 y 02 entregan preview de transiciones y autorización de tarea.
2. Prompt 03 entrega resolución de destino gestionado y comando transaccional idempotente.
3. Se sustituye `UnavailableWorkflowTerminationPolicyGateway` por el adaptador real.
4. Pruebas integradas de los tres modos y aprobación funcional/operacional por tenant.
5. Se habilita la bandera de forma controlada y se monitorizan los códigos de error.

## Rollback

Deshabilitar `FeatureFlags:RADICACION_TERMINATION_POLICY`. P00 no escribe datos, por lo que no requiere compensación ni reversión de estados.

## Estado después de SCRUM-417

La selección de conectores ya usa el gateway real con autorización y pertenencia revalidadas. El
riesgo de exponer una acción gestionada incompleta se controla con
`UnavailableWorkflowManagedDestinationPolicyResolver`: el modo falla cerrado hasta integrar una
capacidad que emita y permita revalidar un token opaco. El rollback continúa siendo de código o
feature flag; no hay datos que compensar.
