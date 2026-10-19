# SCRUM-421 — Identidad del conector y destinatario

Revisión de solo lectura del repositorio legacy y del motor C# vigente. Esta evidencia actualiza la propuesta de token manual de `02-Continuacion-Linea-Base.md`: no se requiere un token nuevo para detectar la eliminación y sustitución del conector por otro ID.

## Administración de conectores

Raíz legacy: `D:/imagenesda/DocuachiNet/DocuArchiNet/`.

| Evidencia | Resultado |
|---|---|
| `workflow/Class_worflow_rutas.vb:4003` | INSERT de conector de Ruta sin proporcionar la clave; usa LastInsertedId y deshabilita AllowMoveEnd/AllowMoveStart. |
| `workflow/Class_worflow_rutas.vb:251` | Eliminación del conector por id_actividades_disponibles_envio. |
| `workflow/Class_flujo_trabajo_workflow.vb:3078` | INSERT de conector de Flujo con origen/destino y usuarios, sin proporcionar la clave; LastInsertedId en 3099 y extremos inmóviles en 3105. |
| `workflow/Class_flujo_trabajo_workflow.vb:3454` | Eliminación por ID_REGISTRO_ACTIVIDAD_ENVIO. |
| `workflow/Class_flujo_trabajo_workflow.vb:5032` | Copia de conectores de un flujo mediante INSERT sin reutilizar la clave anterior. |
| `workflow/Class_actividades_disponibles_envio.vb:113` | UPDATE de flags y requisitos de Ruta conservando ID; no cambia el destino. |
| `workflow/Class_wf_registro_conectores_actividades_envio_flujo_trabajo.vb:201` | UPDATE de flags y requisitos de Flujo conservando ID; no cambia el destino. |

La evidencia respalda la regla del usuario para la administración normal: cambiar extremos requiere reemplazar el conector. No equivale a que todos sus campos sean inmutables. No se verificó el esquema de una base desplegada ni se afirma protección ante restauraciones, reinicios administrativos de secuencias o SQL externo. La no reutilización de IDs es una invariante operativa exigida; los INSERT revisados no solicitan reutilizarlos.

Caso de aceptación: GET devuelve ID A; administración elimina A y crea B; POST conserva StateId pero solicita A; la relectura no encuentra A y devuelve 409 WORKFLOW_CONNECTOR_NOT_AVAILABLE, sin sustituirlo por B aunque tengan el mismo nombre o destino. Adición de B sin eliminar A no invalida A si sigue autorizado. Cambios de requisitos se evalúan con valores vigentes.

## Destinatario indirecto: diferencia comprobada

`MiApp.Services/Service/Workflow/Terminar/WorkflowSuccessorDestinationResolver.cs:51` valida un usuario destino explícito. Si no existe y no aplica balanceo, consulta los grupos activos de la actividad destino: cero rechaza, uno resuelve y múltiples rechazan por ambigüedad.

`MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowSuccessorDestinationRepository.cs` lee grupos_workflow por ruta, actividad y estado activo. La relación grupo–actividad se puede modificar por separado: `workflow/Class_worflow_rutas.vb:4301` asigna id_Actividad y `:4359` la elimina, sin reemplazar el conector.

El DTO actual `WorkflowTransitionDestinationDto` solo publica NombreActividad, no un grupo o destinatario efectivo congelado. Por tanto, la identidad inmutable del conector protege sus extremos y usuario explícito, pero no demuestra que el grupo asociado a la actividad no cambió desde GET.

Recomendación técnica consultada: conservar la resolución del grupo vigente de la misma actividad al confirmar, manteniendo los rechazos existentes de grupo ausente/ambiguo y preservando el motor. Confirmación pendiente por su diferencia con el acuerdo anterior que exigía congelar también el destinatario efectivo. No implementar evidencia firmada ni ampliar frontend mientras se resuelve ese punto específico.

## Acuerdo final posterior del usuario

El cambio del grupo responsable es posible por SQL, pero el procedimiento real de administración exige eliminar primero el conector. Esta confirmación resuelve la consulta anterior. Conservar StateId/idConector, rechazar el ID eliminado con 409 y resolver destinatario vigente con el motor existente. No añadir evidencia firmada ni modificar frontend. La garantía depende del procedimiento administrativo y de no reutilizar IDs; no cubre cambios directos de base que lo omitan. La propuesta de evidencia firmada de 02 queda descartada para este alcance.
