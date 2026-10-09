# Riesgos y compatibilidad

| Riesgo o dependencia | Estado / mitigación |
|---|---|
| JWT anterior a un cambio de permisos | Requiere renovar autenticación; la API no reescribe tokens |
| Resolución de áreas para no gestores | Depende de la política e infraestructura existentes |
| Capacidades confundidas con autorización por registro | Se documenta que son generales y cada endpoint sigue autorizando |
| Consumidores que asumían valores siempre verdaderos | Deben respetar los booleanos reales |
| Consumidores que asumían `ORGANIGRAMA` | Deben aceptar `GLOBAL` o `AREAS_AUTORIZADAS` |
| Serialización mixta en `meta/errors` | Se conserva por compatibilidad y se documenta |
| Advertencia `NU1903` en build | Dependencia vulnerable heredada; no se actualiza dentro de este cambio |
| Cobertura E2E de perfiles | Se ejecutó un perfil autenticado real; las demás combinaciones están en matriz unitaria |
| Puente síncrono legado | `IExpedienteService.Capabilities` se conserva obsoleto para compatibilidad de merge; delega en la operación asíncrona y la API final no lo usa |

## Pendientes de validación externa

- Confirmar en QA al menos un usuario sin `gd.manager.gestion` con áreas autorizadas reales.
- Renovar el JWT tras cambios administrativos de permisos.
- Atender la dependencia reportada por `NU1903` en una tarea separada.

No existen componentes funcionales de SCRUM-414 pendientes de revisión en los repositorios definidos; los puntos anteriores dependen de datos/perfiles de ambiente o mantenimiento transversal.

## Rollback

Revertir coordinadamente los commits de API, Services y DTOs, seguido del commit de integración Core. No aplicar un rollback parcial que restaure el controller síncrono mientras conserve la interfaz asíncrona. No hay migraciones de datos que revertir.
