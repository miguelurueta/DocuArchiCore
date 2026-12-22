# 20-Clases-IOcrRetentionPolicyResolver

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_IOcrRetentionPolicyResolver["IOcrRetentionPolicyResolver [code]"]
<<interface>> code_IOcrRetentionPolicyResolver
code_IOcrRetentionPolicyResolver : +Resolve(retentionPolicy, jobSucceeded) OcrRetentionDecision
```
