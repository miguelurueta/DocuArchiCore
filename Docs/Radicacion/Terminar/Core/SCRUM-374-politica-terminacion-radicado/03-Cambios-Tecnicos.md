# Cambios técnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.DTOs | `DTOs/Radicacion/Terminar` | DTO | Contrato de política | Modo y preview | JSON | Lectura |
| MiApp.Models | `Models/Radicacion/Terminar` | Puerto/Model | Tipos internos Workflow | Tarea y usuario | Resolución | Sin infraestructura |
| MiApp.Repository | `Repositorio/Radicacion/Terminar` | Repository | Consulta DA | Estado y alias | Una fila | Sólo lectura |
| MiApp.Services | `Service/Radicacion/Terminar` | Service | Reglas y errores | Contexto validado | Política/error | Falla cerrada |
| DocuArchi.Api | `Controllers/.../Terminar` | Controller/DI | HTTP y composición | Claims/feature | HTTP | Sin SQL |

## Componentes

- `RadicationCompletionPolicyRepository`: consulta de una sola fila con alias DA y filtro parametrizado por `id_estado_radicado`.
- `RadicationCompletionPolicyService`: valida entrada, pertenencia, estado seleccionable, coherencia de configuración y modo.
- `IWorkflowTerminationPolicyGateway`: puerto tipado, sin SQL ni detalles de transporte.
- `UnavailableWorkflowTerminationPolicyGateway`: implementación temporal sin efectos; nunca inventa URI, destino o comando.
- `RadicationCompletionPolicyController`: frontera autenticada, feature gate temprano y mapeo HTTP.

## Persistencia

No se crea ni se migra ninguna tabla. La lectura usa `ra_rad_estados_modulo_radicacion` y un `LEFT JOIN` con `tipo_doc_entrante` para obtener plantilla, tarea, módulo y requisito de respuesta.

## Convenciones de seguridad

- No se exponen alias, SQL, excepciones ni rutas físicas.
- El `requestId` viene de `HttpContext.TraceIdentifier` y se propaga al contrato.
- `defaulalias` y `usuarioid` son obligatorios; `defaulaliaswf` es opcional.
- La bandera se evalúa antes de acceder a los claims o a cualquier dependencia de negocio.

## Incremento SCRUM-417 — gateway Workflow activo

`IWorkflowTerminationPolicyGateway` deja de usar el adaptador indisponible como implementación
productiva. El nuevo `WorkflowTerminationPolicyGateway` reutiliza la autorización y las lecturas
de preview de Workflow para comprobar, en este orden, identidad Gestión–Workflow, tarea única
seleccionada y activa, propietario efectivo y relación única entre tarea y estado de Radicación.

El request interno incorpora `IdEstadoRadicado`, plantilla, tipo documental y alias Radicación.
Son valores obtenidos por el backend desde claims/configuración allowlisted y persistencia; no se
agregan al request HTTP. Para selección de conector se construye en servidor
`/api/workflow/tareas/{idTarea}/transiciones`. El modo de destino gestionado conserva falla cerrada
hasta que exista un resolvedor compartido que produzca un token revalidable por el comando.

No se añadió SQL, escritura, migración ni registro específico en `Program.cs`.
