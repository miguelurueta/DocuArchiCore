# Ampliación: aplicar la norma al construir APIs

El objetivo incluye el comportamiento del agente durante diseño, implementación y pruebas. No se corrige una API particular. AGENTS, plantilla, borrador de revisión arquitectónica y generación OpenSpec exigen aplicar la [norma](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) y transferir obligaciones a repos hermanos.

`Test-ApiErrorImplementationReview(RepoRoot, Review)` devuelve errores de validación para `apiErrorReview`. `Test-ApiErrorEvidenceFile(RepoRoot, Evidence)` devuelve booleano al comprobar archivo y SHA256, capturando errores de lectura sin imprimir contenido. `Assert-ArchitectureReviewGate` agrega esos errores a su mecanismo existente. No ejecuta `testCommand`, carga código de evidencia ni hace peticiones externas.

```mermaid
flowchart TD
  A[Diseñar contrato y revisar consumidores] --> B[Implementar ERR-01 a ERR-08]
  B --> C[Ejecutar pruebas y revisar resultados]
  C --> D[Registrar explicación y hashes de código, pruebas y resultados]
  D --> E[Gate arquitectónico existente]
  E --> F{Evidencia válida y revisión vigente}
  F -->|Sí| G[Continuar otros controles de publicación]
  F -->|No, modo obligatorio| H[Bloquear y corregir evidencia]
```

La declaración es obligatoria para toda revisión que se publique con esta versión. `not_applicable` requiere motivo, sujeto a revisión humana. No hay detección semántica automática del diff, ni se garantiza corrección por la mera existencia de evidencia. Se conservan modos advisory/off; solo el modo obligatorio bloquea. Los cambios históricos no se reescriben. No se cambia el contrato de `prompt-review` ni su significado.

Validación local realizada:

| Comando | Resultado |
|---|---|
| `npm.cmd --prefix Tools/jira-open run opsxj:test-prompt-review` | PASS: 27 casos textuales, 20 de evidencia y regresión CLI |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-architecture-review-gate` | PASS: gate, revisión vigente, evidencia y publicación simulada |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-new-architecture-tasks` | PASS: generación incluye norma y evidencia |

Los 21 casos cubren evidencia válida, declaración ausente, exclusión justificada/injustificada, alcance inválido, requisito ausente/duplicado, archivos ausentes o modificados en cada categoría, pruebas fallidas, comando/explicación ausentes, compatibilidad nueva/existente y conexión al gate obligatorio. Son fixtures locales; no acreditan comportamiento de APIs reales ni publican a Jira/GitHub.

## Validacion de publicacion
El primer CI remoto identifico dependencia de la pagina de codigos de Windows PowerShell en la prueba de tildes. Se construyen esos caracteres por Unicode y se lee el prompt explicitamente en UTF-8; la regresion CLI incluye entrada acentuada sin BOM. La publicacion paso preflight y PR #712 contiene el manifiesto y revision vinculados a commits. El cierre depende de la validacion remota final y merge.

El runner remoto no autoloaded Get-FileHash al lanzar Windows PowerShell desde pwsh. Get-ApiErrorEvidenceHash calcula SHA256 mediante .NET y libera stream/algoritmo; se verifica con el vector conocido abc. La evidencia no depende de modulos PowerShell opcionales.
