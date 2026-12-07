# Administración — índice de trabajo RBAC

## Implementación pendiente

Usar únicamente estos tres prompts, en este orden. Sus 16 endpoints son propuestos;
pruebas y documentación forman parte de cada entrega.

| Orden | Prompt | Alcance | Endpoints |
|---:|---|---|---:|
| 1 | [Base y consultas](SCRUM-PENDIENTE-plan-implementacion-rbac/PROMPT-01-BASE-Y-CONSULTAS-RBAC.md) | Seguridad compartida de gestión, auditoría/idempotencia y consultas sobre la base existente. | 8 |
| 2 | [Perfiles y usuarios](SCRUM-PENDIENTE-plan-implementacion-rbac/PROMPT-02-GESTION-PERFILES-Y-USUARIOS-RBAC.md) | Crear, editar, activar/desactivar perfiles; asignarlos y revocarlos a usuarios. | 6 |
| 3 | [Permisos del perfil — BE-04](SCRUM-PENDIENTE-plan-implementacion-rbac/PROMPT-BE-04-API-ASIGNAR-REVOCAR-PERMISOS-PERFIL.md) | Asignar/reactivar y revocar permisos de un perfil. | 2 |

El [plan de ejecución](SCRUM-PENDIENTE-plan-implementacion-rbac/PLAN-DE-PROMPTS.md)
es el índice vigente. La [exploración previa](SCRUM-PENDIENTE-plan-implementacion-rbac/EXPLORACION-EXHAUSTIVA-RBAC.md)
identifica componentes, consumidores y brechas; el primer prompt formaliza los contratos.

## Referencias y operación

| Ubicación | Contenido | Uso |
|---|---|---|
| [Plan de implementación](SCRUM-PENDIENTE-plan-implementacion-rbac/README.md) | Tres prompts, inventario de rutas, reglas comunes y evidencia. | Desarrollo pendiente. |
| [Maqueta HTML de RBAC](SCRUM-PENDIENTE-maqueta-frontend-rbac/README.md) | Perfiles, usuarios, permisos y auditoría con componentes reales del frontend. | Revisión de UI e interacción con datos ficticios. |
| [Referencias de la base](Referencias-Base-RBAC/README.md) | Los anteriores BE-01, BE-02, BE-03 y QA-01, renombrados como referencias; guía y criterios de aceptación originales. | Reutilización y regresiones; no agrega pasos. |
| [Antecedente permiso–perfil](SCRUM-PENDIENTE-api-permisos-perfil/README.md) | SQL y evidencias originales de BE-04. | Trazabilidad; sin prompts activos. |
| [Manual de perfil y menú OCR](MANUAL-PASO-A-PASO-PERFIL-RBAC-MENU-OCR-ALMACENAMIENTO.md) | Configuración y comprobación operativa. | Operación manual. |

Para los scripts OCR del manual, ejecutar **00 de prevalidación + 02 de creación**
en la misma conexión y **04 de verificación**. Los IDs nuevos son automáticos;
02 no crea perfiles ni modifica órdenes ajenos. La asignación 03 exige un perfil existente elegido.
Ver [alcance y evidencia del ajuste](../../../Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-sql-ocr-alineado-asistente/README.md).

Las referencias conservan criterios pendientes de comprobación. Esta reorganización
no certifica aceptación funcional ni modifica código o SQL.
