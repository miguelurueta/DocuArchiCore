# SCRUM-488 — 01-Casos-De-Uso

Convención: [code] símbolo C# real; [external] actor externo; [concept] condición o resultado, sin ocultar componentes.

```mermaid
flowchart TD
external_actor["Actor autenticado [external]"]
code_controller["RadicationCompletionPolicyController [code]"]
code_service["RadicationCompletionPolicyService [code]"]
code_gateway["WorkflowTerminationPolicyGateway [code]"]
code_factory["RadicationCompletionPolicyErrorResponseFactory [code]"]
external_actor --> code_controller
code_controller --> code_service
code_service --> code_gateway
code_service --> code_factory
```
