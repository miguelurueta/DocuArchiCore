# Funciones y responsabilidades

| Función | Responsable | Efecto |
|---|---|---|
| `GET .../politica-terminacion` | API | Lee y devuelve política o error HTTP. |
| `GetAsync` | Servicio Radicación | Aplica autorización y matriz de modo. |
| `GetAsync` | Repositorio Radicación | Ejecuta únicamente una consulta de lectura. |
| `ResolveAsync` | Puerto Workflow | Contrato para futuro preview/validación de tarea. |
| `UnavailableWorkflowTerminationPolicyGateway` | P00 | Declara falta de capacidad, sin llamadas remotas ni mutaciones. |

## Invariantes

1. La lectura no abre transacción de escritura ni actualiza estados.
2. Si no hay configuración, pertenencia o tarea válida, no hay política accionable.
3. Un modo Workflow requiere un adaptador Workflow real para quedar disponible.
4. La acción `close-radication` es una intención de interfaz; P00 no contiene su comando.

## Detalle de funciones

### GetPolicy

- Ruta: `GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion`.
- Firma: `Task<ActionResult<AppResponses<RadicationCompletionPolicyDto>>> GetPolicy(long, CancellationToken)`.
- Responsabilidad: aplicar feature gate, validar claims y delegar al servicio.
- Parametros: identificador de estado y cancelación de la solicitud.
- Retorno: `200` con política o código HTTP controlado.
- Errores: catálogo de terminación, siempre sanitizado.
- Dependencias: feature toggle, validación de claims y servicio de política.
- Observabilidad: propaga `requestId`.
- Pruebas: flag apagada, claims y contrato exitoso.

### GetAsync

- Ruta: caso de uso `MiApp.Services/Service/Radicacion/Terminar/RadicationCompletionPolicyService.cs`.
- Firma: `Task<AppResponses<RadicationCompletionPolicyDto>> GetAsync(long, int, string, string?, string, CancellationToken)`.
- Responsabilidad: validar pertenencia y resolver el modo.
- Parametros: estado, usuario de gestión, alias DA/Workflow y `requestId`.
- Retorno: política declarativa o `AppResponses` de fallo.
- Errores: acceso, configuración, conflicto o capacidad Workflow.
- Dependencias: repositorio de usuario, repositorio de política y puerto Workflow.
- Observabilidad: conserva `requestId` y código funcional.
- Pruebas: tres modos, conflicto y acceso cruzado.
