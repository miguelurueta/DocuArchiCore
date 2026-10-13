# Contratos

El contrato HTTP existente permanece:

```text
GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion
Authorization: Bearer <token>
Response: AppResponses<RadicationCompletionPolicyDto>
```

No hay body ni campos autoritativos nuevos. El DTO conserva exactamente `PolicyVersion`, `Mode`,
`Action`, `Workflow` y `NextAction`.

Para `WorkflowConnectorSelection`, `workflow.taskId` y
`workflow.transitionsPreviewUri=/api/workflow/tareas/{idTarea}/transiciones` sólo aparecen después
de revalidar autorización y pertenencia. Para `WorkflowManagedDestination`, si el resolvedor
compartido no está disponible se devuelve `WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE` sin token,
destino o URI parcial.

Los errores conservan `AppResponses<T>`, `Code`, `UserMessage` seguro y `requestId`. No se exponen
alias, SQL, connection strings, excepciones, tokens ni rutas físicas.
