# SCRUM-488 — 04-Clases

Convención: [code] símbolo C# real; [external] actor externo; [concept] condición o resultado, sin ocultar componentes.

```mermaid
classDiagram
class code_repository["RadicationCompletionPolicyRepository [code]"]
class code_irepository["IRadicationCompletionPolicyRepository [code]"]
class code_service["RadicationCompletionPolicyService [code]"]
class code_controller["RadicationCompletionPolicyController [code]"]
class code_gateway["WorkflowTerminationPolicyGateway [code]"]
code_repository ..|> code_irepository
```
