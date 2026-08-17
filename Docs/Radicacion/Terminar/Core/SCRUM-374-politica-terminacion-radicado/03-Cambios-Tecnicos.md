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
